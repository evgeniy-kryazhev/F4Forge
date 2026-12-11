#include "../extensions/transport.h"
#include "components.h"
#include <algorithm>
#include <array>
#include <map>
#include <optional>

namespace f4forge::ui {
namespace {

std::string MenuArgument(const DataValue& arguments, const char* key)
{
    auto value = arguments.at(key).get<std::string>();
    if (value.empty() || value.find('\0') != std::string::npos) {
        throw std::invalid_argument(std::string(key) + " must be a nonempty string without null characters.");
    }
    return value;
}

RE::UI& RequireUi()
{
    auto* ui = RE::UI::GetSingleton();
    if (ui == nullptr) {
        throw std::runtime_error("The game UI is unavailable.");
    }
    return *ui;
}

std::vector<std::string> RegisteredMenus()
{
    const auto* ui = RE::UI::GetSingleton();
    std::vector<std::string> names;
    if (ui != nullptr) {
        const RE::BSAutoReadLock lock{ RE::UI::GetMenuMapRWLock() };
        names.reserve(ui->menuMap.size());
        for (const auto& entry : ui->menuMap) {
            names.emplace_back(entry.first.c_str());
        }
    }
    std::ranges::sort(names);
    return names;
}

DataValue MenuSnapshot(const std::string& menuName)
{
    const auto* ui = RE::UI::GetSingleton();
    if (ui == nullptr) {
        return nullptr;
    }
    const RE::BSFixedString name{ menuName };
    const auto menu = ui->GetMenu(name);
    if (!menu) {
        return nullptr;
    }
    return {
        { "name", name.c_str() },
        { "isOpen", menu->OnStack() },
        { "usesCursor", menu->UsesCursor() },
        { "hasMovie", static_cast<bool>(menu->uiMovie) },
        { "rendererName", menu->customRendererName.c_str() }
    };
}

struct MenuDefinition {
    std::string moviePath;
    std::string menuObjectPath;

    bool operator==(const MenuDefinition&) const = default;
};

// The engine keeps menu factories in its registry. Store only copied asset
// settings here; factories never retain a channel or call back into a plugin.
std::map<std::string, MenuDefinition, std::less<>> menuDefinitions;

MenuDefinition ReadDefinition(const DataValue& arguments)
{
    auto movie = MenuArgument(arguments, "moviePath");
    std::ranges::replace(movie, '\\', '/');
    const std::filesystem::path path(movie);
    if (!movie.starts_with("Interface/") || !movie.ends_with(".swf") ||
        movie.find(':') != std::string::npos || std::ranges::find(path, std::filesystem::path("..")) != path.end()) {
        throw std::invalid_argument("moviePath must name an SWF under Interface/.");
    }
    auto object = arguments.value("menuObjectPath", std::string{});
    if (object.find('\0') != std::string::npos) {
        throw std::invalid_argument("menuObjectPath cannot contain null characters.");
    }
    return {std::move(movie), std::move(object)};
}

RE::IMenu* CreateMenu(const RE::UIMessage& message) noexcept
{
    try {
        extensions::RequireGameThread();
        const auto definition = menuDefinitions.find(message.menu.c_str());
        const auto manager = RE::BSScaleformManager::GetSingleton();
        if (definition == menuDefinitions.end() || manager == nullptr || manager->loader == nullptr) {
            throw std::runtime_error("The custom menu definition or Scaleform loader is unavailable.");
        }
        auto menu = std::make_unique<RE::GameMenuBase>();
        menu->menuName = message.menu;
        if (!manager->LoadMovieEx(*menu, definition->second.moviePath, definition->second.menuObjectPath)) {
            throw std::runtime_error("Could not load custom menu SWF: " + definition->second.moviePath);
        }
        return menu.release();
    } catch (const std::exception& exception) {
        game_events::Host().Report(exception.what());
    } catch (...) {
        game_events::Host().Report("Unknown custom menu factory failure.");
    }
    return nullptr;
}

std::optional<RE::UI::Create_t*> RegisteredFactory(const RE::UI& ui, const RE::BSFixedString& name)
{
    const RE::BSAutoReadLock lock{ RE::UI::GetMenuMapRWLock() };
    const auto entry = ui.menuMap.find(name);
    if (entry == ui.menuMap.end()) {
        return std::nullopt;
    }
    return entry->second.create;
}

void RegisterMenu(const DataValue& arguments)
{
    auto& ui = RequireUi();
    const RE::BSFixedString name{ MenuArgument(arguments, "menuName") };
    auto definition = ReadDefinition(arguments);
    const auto factory = RegisteredFactory(ui, name);
    if (factory.has_value()) {
        const auto existing = menuDefinitions.find(name.c_str());
        if (*factory == &CreateMenu && existing != menuDefinitions.end() && existing->second == definition) {
            return;
        }
        throw std::invalid_argument("A menu is already registered under that name.");
    }

    const auto entry = menuDefinitions.insert_or_assign(name.c_str(), std::move(definition)).first;
    try {
        ui.RegisterMenu(entry->first.c_str(), &CreateMenu);
    } catch (...) {
        // Keep the definition if the engine installed the factory before failing.
        if (RegisteredFactory(ui, name) != &CreateMenu) {
            menuDefinitions.erase(entry);
        }
        throw;
    }
    if (RegisteredFactory(ui, name) == &CreateMenu) {
        return;
    }
    menuDefinitions.erase(entry);
    throw std::runtime_error("The engine did not register the custom menu.");
}

struct Route {
    const char* name;
    DataValue (*invoke)(const DataValue&);
};

constexpr std::array routes{
    Route{"ui.is_available", [](const DataValue&) -> DataValue {
        return RE::UI::GetSingleton() != nullptr;
    }},
    Route{"ui.get_registered_menus", [](const DataValue&) -> DataValue {
        return RegisteredMenus();
    }},
    Route{"ui.get_menu", [](const DataValue& arguments) -> DataValue {
        return MenuSnapshot(MenuArgument(arguments, "menuName"));
    }},
    Route{"ui.is_menu_open", [](const DataValue& arguments) -> DataValue {
        const auto name = MenuArgument(arguments, "menuName");
        const auto* ui = RE::UI::GetSingleton();
        return ui != nullptr && ui->GetMenuOpen(name);
    }},
    Route{"ui.custom_renderer_has_quads", [](const DataValue& arguments) -> DataValue {
        return RequireUi().CustomRendererHasQuads(MenuArgument(arguments, "rendererName"));
    }},
    Route{"ui.refresh_cursor", [](const DataValue&) -> DataValue {
        RequireUi().RefreshCursor();
        return true;
    }},
    Route{"ui.update_controller_type", [](const DataValue&) -> DataValue {
        RequireUi().UpdateControllerType();
        return true;
    }},
    Route{"ui.register_menu", [](const DataValue& arguments) -> DataValue {
        RegisterMenu(arguments);
        return true;
    }},
};

Channel* owner = nullptr;
std::array<std::uint64_t, routes.size()> registrations{};

void Start(Channel& channel, const std::filesystem::path&)
{
    owner = &channel;
    for (std::size_t index = 0; index < routes.size(); ++index) {
        const auto& route = routes[index];
        registrations[index] = channel.Add(route.name, [invoke = route.invoke](const DataValue& arguments) {
            extensions::RequireGameThread();
            return invoke(arguments);
        });
    }
}

void Stop()
{
    for (auto& registration : registrations) {
        if (registration != 0) {
            owner->Remove(registration);
            registration = 0;
        }
    }
    owner = nullptr;
}

const ComponentRegistration component({"ui.menus", Start, Stop});

}
}
