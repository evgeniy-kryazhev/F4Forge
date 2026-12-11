#include "../extensions/transport.h"
#include "components.h"
#include "setting_values.h"

#include <unordered_set>

namespace f4forge::game_data
{
namespace
{
enum class Collection
{
    Game,
    Ini,
    IniPreferences,
    EffectiveIni
};

enum class FileOperation
{
    Read,
    Write,
    ReadFromProfile
};

using NativeCollection = RE::SettingCollection<RE::Setting>;

class RegisteredSettingValue final : public RE::Setting
{
public:
    RegisteredSettingValue(const char* key, bool preference) :
        Setting(key, std::int32_t{}), preference_(preference)
    {
        if (GetType() == SETTING_TYPE::kString)
        {
            SetString(nullptr);
        }
    }

    bool IsPrefSetting() override { return preference_; }

private:
    bool preference_;
};

struct RegisteredSetting
{
    RegisteredSetting(std::string key, Collection collection) :
        name(std::move(key)), value(name.c_str(), collection == Collection::IniPreferences)
    {}

    std::string name;
    RegisteredSettingValue value;
};

// These records are referenced directly by the engine for the game process.
// Only the explicit removal path can destroy a record while that process is running.
std::unordered_map<RE::Setting*, RegisteredSetting*> registered;
Channel* channel = nullptr;
std::array<std::uint64_t, 6> routes{};

void RequireSettingsReady()
{
    extensions::RequireGameThread();
    if (!game_events::Host().DataReady())
    {
        throw std::runtime_error("Game settings are unavailable until game data is ready.");
    }
}

Collection ReadCollection(const DataValue& request)
{
    const auto& value = request.at("collection");
    if (!value.is_number_integer() || value < 0 || value > std::to_underlying(Collection::EffectiveIni))
    {
        throw std::invalid_argument("Unknown settings collection.");
    }
    return static_cast<Collection>(value.get<int>());
}

std::string ReadName(const DataValue& name)
{
    auto key = name.get<std::string>();
    if (key.empty() || key.find('\0') != std::string::npos)
    {
        throw std::invalid_argument("Expected a nonempty setting name without NUL.");
    }
    return key;
}

void OnGameDataReady(game_events::Runtime& runtime, const game_events::Message& message)
{
    if (!message.Is(game_events::MessageType::GameDataReady) || !runtime.DataReady())
    {
        return;
    }
    const auto initialize = [] {
        if (game_events::Host().DataReady() && RE::GameSettingCollection::GetSingleton() == nullptr)
        {
            RE::GameSettingCollection::InitCollection();
        }
    };
    if (threading::IsGameThread())
    {
        initialize();
    }
    else
    {
        extensions::Queue(initialize);
    }
}

RE::INISettingCollection* IniCollection(Collection collection)
{
    if (collection == Collection::IniPreferences)
    {
        return RE::INIPrefSettingCollection::GetSingleton();
    }
    return RE::INISettingCollection::GetSingleton();
}

NativeCollection& RequireCollection(Collection collection)
{
    if (collection == Collection::EffectiveIni)
    {
        throw std::invalid_argument("Choose a concrete settings collection for changes.");
    }
    auto* native = collection == Collection::Game
        ? static_cast<NativeCollection*>(RE::GameSettingCollection::GetSingleton())
        : static_cast<NativeCollection*>(IniCollection(collection));
    if (native == nullptr)
    {
        throw std::runtime_error("The engine settings collection is unavailable.");
    }
    return *native;
}

RE::Setting* FindIni(RE::INISettingCollection* collection, const std::string& key)
{
    if (collection == nullptr)
    {
        return nullptr;
    }
    auto* setting = collection->GetSetting(key);
    // The allocating engine setter changes an owned string key's prefix to 'S'.
    if (setting == nullptr && (key.front() == 's' || key.front() == 'S'))
    {
        auto alternate = key;
        alternate.front() = key.front() == 's' ? 'S' : 's';
        setting = collection->GetSetting(alternate);
    }
    return setting;
}

RE::Setting* FindSetting(Collection& collection, const std::string& key)
{
    if (collection == Collection::EffectiveIni)
    {
        collection = Collection::IniPreferences;
        auto* preference = FindIni(IniCollection(collection), key);
        if (preference != nullptr)
        {
            return preference;
        }
        collection = Collection::Ini;
        auto* exact = RE::GetINISetting(key);
        return exact != nullptr ? exact : FindIni(IniCollection(collection), key);
    }
    if (collection == Collection::Game)
    {
        return static_cast<RE::GameSettingCollection&>(RequireCollection(collection)).GetSetting(key);
    }
    return FindIni(static_cast<RE::INISettingCollection*>(&RequireCollection(collection)), key);
}

RE::Setting& RequireSetting(Collection collection, const std::string& key)
{
    auto* setting = FindSetting(collection, key);
    if (setting == nullptr)
    {
        throw std::invalid_argument("Setting was not found: " + key);
    }
    return *setting;
}

DataValue Snapshot(Collection collection, RE::Setting& setting)
{
    return {
        {"name", std::string(setting.GetKey())},
        {"collection", std::to_underlying(collection)},
        {"isPreference", setting.IsPrefSetting()},
        {"value", ReadSettingValue(setting)}
    };
}

DataValue Get(const DataValue& request)
{
    RequireSettingsReady();
    auto collection = ReadCollection(request);
    auto* setting = FindSetting(collection, ReadName(request.at("name")));
    return setting != nullptr ? Snapshot(collection, *setting) : DataValue(nullptr);
}

DataValue Set(const DataValue& request)
{
    RequireSettingsReady();
    const auto collection = ReadCollection(request);
    RequireCollection(collection);
    auto& setting = RequireSetting(collection, ReadName(request.at("name")));
    WriteSettingValue(setting, request.at("value"));
    return Snapshot(collection, setting);
}

DataValue SetFloats(const DataValue& request)
{
    RequireSettingsReady();
    const auto collection = ReadCollection(request);
    RequireCollection(collection);
    const auto& updates = request.at("updates");
    if (!updates.is_array())
    {
        throw std::invalid_argument("Expected an array of setting updates.");
    }

    std::vector<std::pair<RE::Setting*, float>> writes;
    writes.reserve(updates.size());
    std::unordered_set<RE::Setting*> seen;
    for (const auto& update : updates)
    {
        const auto name = ReadName(update.at("name"));
        auto& setting = RequireSetting(collection, name);
        if (setting.GetType() != RE::Setting::SETTING_TYPE::kFloat || !seen.insert(&setting).second)
        {
            throw std::invalid_argument("Expected a unique floating-point setting: " + name);
        }
        writes.emplace_back(&setting, ReadFiniteSettingFloat(update.at("value")));
    }
    for (const auto& [setting, value] : writes)
    {
        setting->SetFloat(value);
    }
    return writes.size();
}

DataValue Add(const DataValue& request)
{
    RequireSettingsReady();
    auto collection = ReadCollection(request);
    auto& native = RequireCollection(collection);
    auto key = ReadName(request.at("name"));
    if (FindSetting(collection, key) != nullptr)
    {
        throw std::invalid_argument("Setting already exists: " + key);
    }
    if (collection != Collection::Game)
    {
        const auto separator = key.find(':');
        if (separator <= 1 || separator >= key.size() - 1)
        {
            throw std::invalid_argument("An INI setting key must include a name and a section.");
        }
    }
    if (key.front() == 'S')
    {
        // The engine reserves 'S' for an allocated buffer; begin with a borrowed key.
        key.front() = 's';
    }
    auto entry = std::make_unique<RegisteredSetting>(key, collection);
    auto* value = &entry->value;
    WriteSettingValue(*value, request.at("value"));
    const auto result = Snapshot(collection, *value);
    if (!registered.emplace(value, entry.get()).second)
    {
        throw std::runtime_error("The new setting's address is already registered.");
    }
    native.Add(value);
    auto* owned = entry.release();
    if (FindSetting(collection, key) != value)
    {
        registered.erase(value);
        entry.reset(owned);
        throw std::runtime_error("The engine did not add setting: " + key);
    }
    return result;
}

DataValue Remove(const DataValue& request)
{
    RequireSettingsReady();
    auto collection = ReadCollection(request);
    auto& native = RequireCollection(collection);
    const auto key = ReadName(request.at("name"));
    auto* setting = FindSetting(collection, key);
    if (setting == nullptr)
    {
        return false;
    }
    const auto entry = registered.find(setting);
    if (entry == registered.end())
    {
        throw std::invalid_argument("Only settings registered through F4Forge can be removed.");
    }
    native.Remove(setting);
    if (FindSetting(collection, key) == setting)
    {
        throw std::runtime_error("The engine did not remove setting: " + key);
    }
    const std::unique_ptr<RegisteredSetting> removed(entry->second);
    registered.erase(entry);
    return true;
}

class OpenSettingsFile
{
public:
    OpenSettingsFile(NativeCollection& collection, bool write) :
        collection_(collection), open_(collection.Open(write))
    {}

    OpenSettingsFile(const OpenSettingsFile&) = delete;
    OpenSettingsFile& operator=(const OpenSettingsFile&) = delete;

    ~OpenSettingsFile()
    {
        if (open_)
        {
            collection_.Close();
        }
    }

    bool IsOpen() const { return open_; }

    bool Close()
    {
        open_ = false;
        return collection_.Close();
    }

private:
    NativeCollection& collection_;
    bool open_;
};

DataValue Synchronize(const DataValue& request)
{
    RequireSettingsReady();
    const auto collection = ReadCollection(request);
    if (collection != Collection::Ini && collection != Collection::IniPreferences)
    {
        throw std::invalid_argument("File operations require a concrete INI settings collection.");
    }
    auto& native = RequireCollection(collection);
    if (native.handle != nullptr)
    {
        throw std::runtime_error("The engine settings file is already open.");
    }

    const auto& mode = request.at("operation");
    if (!mode.is_number_integer() || mode < 0 || mode > std::to_underlying(FileOperation::ReadFromProfile))
    {
        throw std::invalid_argument("Unknown settings file operation.");
    }
    const auto operation = static_cast<FileOperation>(mode.get<int>());
    const auto& name = request.at("name");
    if (operation == FileOperation::ReadFromProfile)
    {
        if (!name.is_null())
        {
            throw std::invalid_argument("Reading from a profile applies to the whole collection.");
        }
        return native.ReadSettingsFromProfile();
    }

    auto* setting = name.is_null() ? nullptr : &RequireSetting(collection, ReadName(name));
    const bool write = operation == FileOperation::Write;
    OpenSettingsFile file(native, write);
    if (!file.IsOpen())
    {
        return false;
    }
    bool succeeded;
    if (setting != nullptr)
    {
        succeeded = write ? native.WriteSetting(*setting) : native.ReadSetting(*setting);
    }
    else if (write)
    {
        const auto& ini = static_cast<RE::INISettingCollection&>(native);
        succeeded = ini.settings.empty() || native.WriteSettings();
    }
    else
    {
        succeeded = native.ReadSettings();
    }
    return file.Close() && succeeded;
}

void Start(Channel& owner, const std::filesystem::path&)
{
    channel = &owner;
    routes[0] = owner.Add("game.settings.get", Get);
    routes[1] = owner.Add("game.settings.set", Set);
    routes[2] = owner.Add("game.settings.set_floats", SetFloats);
    routes[3] = owner.Add("game.settings.add", Add);
    routes[4] = owner.Add("game.settings.remove", Remove);
    routes[5] = owner.Add("game.settings.synchronize", Synchronize);
}

void Stop()
{
    if (channel != nullptr)
    {
        for (auto& route : routes)
        {
            if (route != 0)
            {
                channel->Remove(std::exchange(route, 0));
            }
        }
        channel = nullptr;
    }
}

const ComponentRegistration component({"game.settings", Start, Stop});
const game_events::AdapterRegistration adapter({"settings.collection", OnGameDataReady, [] {}, 90});
}
}
