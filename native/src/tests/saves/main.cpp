#include "../../modules/saves/base64.h"
#include "../../modules/saves/save_data_routes.h"
#include <iostream>
#include <stdexcept>
#include <string>

namespace {

using f4forge::Channel;
using f4forge::DataValue;
using namespace f4forge::saves;

void Require(bool condition, const char* message)
{
    if (!condition) {
        throw std::runtime_error(message);
    }
}

bool Throws(auto&& action)
{
    try {
        action();
    } catch (const std::invalid_argument&) {
        return true;
    }
    return false;
}

Bytes Text(std::string_view text)
{
    return Bytes(text.begin(), text.end());
}

// Moves the store's records into a reverted store, as a save and a load do.
void Reload(const SaveDataStore& store, SaveDataStore& loaded)
{
    const auto records = store.Records();
    loaded.Clear();
    for (const auto& record : records) {
        Require(!loaded.Load(record.type, record.version, record.payload), "A written record did not load");
    }
}

DataValue Call(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto& serializer = channel.Serializer();
    const auto request = serializer.Serialize({{"method", method}, {"arguments", arguments}});
    return serializer.Deserialize(channel.Call(request));
}

DataValue Value(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto response = Call(channel, method, arguments);
    if (!response.at("success").get<bool>()) {
        throw std::runtime_error(method + std::string(" failed: ") + response.at("error").at("message").get<std::string>());
    }
    return response.at("value");
}

std::string Failure(Channel& channel, const char* method, const DataValue& arguments)
{
    const auto response = Call(channel, method, arguments);
    Require(!response.at("success").get<bool>(), "Expected the call to fail");
    return response.at("error").at("message").get<std::string>();
}

bool Contains(const std::string& text, const char* fragment)
{
    return text.find(fragment) != std::string::npos;
}

void Base64()
{
    Require(EncodeBase64({}).empty() && DecodeBase64("").empty(), "Empty data round trip failed");
    Require(EncodeBase64(Text("f")) == "Zg==" && EncodeBase64(Text("fo")) == "Zm8=" && EncodeBase64(Text("foo")) == "Zm9v",
        "Encoding does not match RFC 4648");
    Require(DecodeBase64("Zm9vYg==") == Text("foob") && DecodeBase64("Zm9vYmE=") == Text("fooba"), "Decoding failed");
    Bytes all;
    for (int value = 0; value < 256; ++value) {
        all.push_back(static_cast<std::uint8_t>(value));
    }
    Require(DecodeBase64(EncodeBase64(all)) == all, "Binary round trip failed");
    Require(Throws([] { DecodeBase64("Zg="); }) && Throws([] { DecodeBase64("Z!=="); })
        && Throws([] { DecodeBase64("Zg==Zg=="); }) && Throws([] { DecodeBase64("Z=g="); }), "Invalid base64 was accepted");
}

void RoundTripAndIsolation()
{
    SaveDataStore store;
    store.Set("Alpha", "state", Text("one"));
    store.Set("Alpha", "Ключ Ω 🎮", Bytes{0, 255, 0});
    store.Set("Beta.Mod-2_x", "state", Text("two"));
    store.Set("Alpha", "state", Text("updated"));
    Require(store.Get("Alpha", "state") == Text("updated") && store.Get("Beta.Mod-2_x", "state") == Text("two"),
        "Plugin IDs share entries");
    Require(!store.Get("Gamma", "state"), "A missing plugin has data");
    Require(store.Keys("Alpha") == std::vector<std::string>{"state", "Ключ Ω 🎮"} && store.Keys("Gamma").empty(),
        "Keys leaked between plugins");

    SaveDataStore loaded;
    Reload(store, loaded);
    Require(loaded.Get("Alpha", "Ключ Ω 🎮") == Bytes{0, 255, 0} && loaded.Get("Alpha", "state") == Text("updated"),
        "Unicode key or binary value did not survive the co-save");
    Require(loaded.PluginIds() == std::vector<std::string>{"Alpha", "Beta.Mod-2_x"}, "Plugin list changed");
    Require(loaded.TotalBytes() == store.TotalBytes(), "Size accounting changed on load");

    Require(store.Remove("Alpha", "state") && !store.Remove("Alpha", "state"), "Remove result is wrong");
    Require(store.Get("Beta.Mod-2_x", "state") == Text("two"), "Remove crossed plugins");
    store.Set("Alpha", "empty", {});
    Require(store.Get("Alpha", "empty") == Bytes{}, "An empty value is not stored");
}

void Limits()
{
    SaveDataStore store;
    Require(Throws([&] { store.Set("", "key", {}); }) && Throws([&] { store.Set("bad id", "key", {}); })
        && Throws([&] { store.Set("bad/id", "key", {}); }) && Throws([&] { store.Set(std::string(129, 'a'), "key", {}); }),
        "An invalid plugin ID was accepted");
    store.Set(std::string(128, 'a'), std::string(256, 'k'), {});
    Require(Throws([&] { store.Set("Alpha", "", {}); }) && Throws([&] { store.Set("Alpha", std::string(257, 'k'), {}); })
        && Throws([&] { store.Set("Alpha", std::string("a\0b", 3), {}); }) && Throws([&] { store.Set("Alpha", "\xC0\xAF", {}); })
        && Throws([&] { store.Set("Alpha", "\xED\xA0\x80", {}); }), "An invalid key was accepted");
    store.Set("Alpha", "max", Bytes(MaxValueBytes));
    Require(Throws([&] { store.Set("Alpha", "big", Bytes(MaxValueBytes + 1)); }), "An oversized value was accepted");

    SaveDataStore full;
    std::size_t index = 0;
    while (full.TotalBytes() + MaxValueBytes + 16 <= MaxTotalBytes) {
        full.Set("Alpha", "k" + std::to_string(index++), Bytes(MaxValueBytes));
    }
    const auto before = full.TotalBytes();
    Require(Throws([&] { full.Set("Alpha", "overflow", Bytes(MaxValueBytes)); }), "The total limit was not enforced");
    Require(full.TotalBytes() == before && !full.Get("Alpha", "overflow"), "A rejected set changed the store");
    full.Set("Alpha", "k0", Bytes(10));
    Require(full.TotalBytes() < before, "Replacing a value did not release its size");
}

Bytes EntryPayload(std::string_view pluginId, std::string_view key, const Bytes& value)
{
    Bytes payload;
    const auto length = [&](std::uint64_t number, int bytes) {
        for (int index = 0; index < bytes; ++index) {
            payload.push_back(static_cast<std::uint8_t>(number >> (8 * index)));
        }
    };
    length(pluginId.size(), 2);
    payload.insert(payload.end(), pluginId.begin(), pluginId.end());
    length(key.size(), 2);
    payload.insert(payload.end(), key.begin(), key.end());
    length(value.size(), 4);
    payload.insert(payload.end(), value.begin(), value.end());
    return payload;
}

void CorruptRecords()
{
    SaveDataStore store;
    const auto good = EntryPayload("Alpha", "key", Text("value"));
    Require(store.Records().empty(), "An empty store wrote records");
    Require(!store.Load(EntryRecordType, EntryRecordVersion, good), "A valid record was rejected");

    auto truncated = good;
    truncated.pop_back();
    auto extended = good;
    extended.push_back(0);
    auto badLength = EntryPayload("Alpha", "other", Text("value"));
    badLength[0] = 0xFF;
    Require(store.Load(EntryRecordType, EntryRecordVersion, truncated).has_value(), "A truncated record loaded");
    Require(store.Load(EntryRecordType, EntryRecordVersion, extended).has_value(), "A record with trailing bytes loaded");
    Require(store.Load(EntryRecordType, EntryRecordVersion, badLength).has_value(), "A record with a bad length loaded");
    Require(store.Load(EntryRecordType, EntryRecordVersion, {}).has_value(), "An empty record loaded");
    Require(store.Load(EntryRecordType, EntryRecordVersion, EntryPayload("bad id", "key", {})).has_value(),
        "A record with an invalid plugin ID loaded");
    Require(store.Load(EntryRecordType, EntryRecordVersion, EntryPayload("Alpha", "\xFF", {})).has_value(),
        "A record with an invalid key loaded");
    Require(store.Load(EntryRecordType, 2, EntryPayload("Alpha", "future", {})).has_value(), "An unknown version loaded");
    Require(store.Load(0x12345678, EntryRecordVersion, EntryPayload("Alpha", "other", {})).has_value(), "An unknown type loaded");
    Require(store.Keys("Alpha") == std::vector<std::string>{"key"} && store.Get("Alpha", "key") == Text("value"),
        "A skipped record changed the store or the valid record was lost");
}

void OrphansAndRevert()
{
    // A plugin that is not installed never calls the store: its entries are carried over
    // byte for byte through any number of saves and loads.
    SaveDataStore store;
    const Bytes orphan{1, 2, 3, 0, 255};
    store.Set("Removed.Plugin", "progress", orphan);
    store.Set("Installed", "state", Text("a"));
    SaveDataStore next;
    Reload(store, next);
    next.Set("Installed", "state", Text("b"));
    SaveDataStore later;
    Reload(next, later);
    Reload(later, next);
    Require(next.Get("Removed.Plugin", "progress") == orphan && next.Get("Installed", "state") == Text("b"),
        "Orphaned plugin data was not carried over unchanged");
    Require(next.PluginIds() == std::vector<std::string>{"Installed", "Removed.Plugin"}, "Orphaned plugin is not listed");

    next.Clear();
    Require(next.PluginIds().empty() && next.TotalBytes() == 0 && next.Records().empty(), "Revert left data behind");
}

void Routes()
{
    Channel channel;
    SaveDataStore store;
    bool loaded = false;
    {
        SaveDataRoutes routes(channel, store, [&](std::uint32_t formId) -> std::optional<std::uint32_t> {
            if (!loaded) {
                throw std::invalid_argument("No saved game is loaded.");
            }
            return formId == 0x05000001 ? std::optional<std::uint32_t>(0x07000001) : std::nullopt;
        });
        Require(channel.RegisteredMethods().size() == 6, "Save data routes are registered");

        Require(Value(channel, "saves.set_data", {{"pluginId", "Alpha"}, {"key", "Ключ"}, {"data", "AP8A"}}) == true,
            "set_data failed");
        Require(Value(channel, "saves.get_data", {{"pluginId", "Alpha"}, {"key", "Ключ"}}) == "AP8A", "get_data changed data");
        Require(store.Get("Alpha", "Ключ") == Bytes{0, 255, 0}, "Data was not stored as bytes");
        Require(Value(channel, "saves.get_data", {{"pluginId", "Beta"}, {"key", "Ключ"}}).is_null(), "Another plugin read data");
        Require(Value(channel, "saves.list_keys", {{"pluginId", "Alpha"}}) == DataValue({"Ключ"}), "list_keys is wrong");
        Require(Value(channel, "saves.list_keys", {{"pluginId", "Beta"}}) == DataValue::array(), "Keys leaked");
        Require(Value(channel, "saves.list_plugins", DataValue::object()) == DataValue({"Alpha"}), "list_plugins is wrong");
        Require(Value(channel, "saves.remove_data", {{"pluginId", "Beta"}, {"key", "Ключ"}}) == false
            && Value(channel, "saves.remove_data", {{"pluginId", "Alpha"}, {"key", "Ключ"}}) == true,
            "remove_data crossed plugins or lost its result");

        Require(Contains(Failure(channel, "saves.set_data", {{"key", "k"}, {"data", ""}}), "pluginId"), "Missing pluginId accepted");
        Require(Contains(Failure(channel, "saves.set_data", {{"pluginId", "../x"}, {"key", "k"}, {"data", ""}}), "pluginId"),
            "Invalid pluginId accepted");
        Require(Contains(Failure(channel, "saves.set_data", {{"pluginId", "Alpha"}, {"key", "k"}, {"data", "%%%%"}}), "base64"),
            "Invalid data accepted");
        Require(Contains(Failure(channel, "saves.set_data", {{"pluginId", "Alpha"}, {"key", "k"}, {"data", 5}}), "data"),
            "Non-text data accepted");
        Require(Contains(Failure(channel, "saves.get_data", {{"pluginId", "Alpha"}}), "key"), "Missing key accepted");
        const auto big = EncodeBase64(Bytes(MaxValueBytes + 1));
        Require(Contains(Failure(channel, "saves.set_data", {{"pluginId", "Alpha"}, {"key", "k"}, {"data", big}}), "256 KiB"),
            "Oversized data accepted");

        Require(Contains(Failure(channel, "saves.resolve_form_id", {{"formId", 0x05000001}}), "No saved game"),
            "Resolution before a load was accepted");
        loaded = true;
        Require(Value(channel, "saves.resolve_form_id", {{"formId", 0x05000001}}) == 0x07000001, "Form ID was not resolved");
        Require(Value(channel, "saves.resolve_form_id", {{"formId", 0x09000001}}).is_null(), "A missing plugin's form resolved");
        Require(Contains(Failure(channel, "saves.resolve_form_id", {{"formId", 0}}), "formId"), "Zero form ID accepted");
    }
    Require(channel.RegisteredMethods().empty(), "Routes are removed on destruction");
    Require(Throws([&] { SaveDataRoutes routes(channel, store, nullptr); }) && channel.RegisteredMethods().empty(),
        "A missing resolver was accepted");
}

}

int main()
{
    try {
        Base64();
        RoundTripAndIsolation();
        Limits();
        CorruptRecords();
        OrphansAndRevert();
        Routes();
        std::cout << "Saved plugin data tests passed.\n";
        return 0;
    } catch (const std::exception& exception) {
        std::cerr << exception.what() << '\n';
        return 1;
    }
}
