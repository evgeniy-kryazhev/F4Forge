#include "../extensions/transport.h"
#include "components.h"
#include "settings.h"
#include <atomic>
#include <map>
#include <memory>

namespace f4forge::dear_modding_ui
{
namespace
{
struct Label
{
    std::string text;
    std::string icon;
    bool operator==(const Label&) const = default;
};

struct Placement
{
    Label label;
    std::int32_t order;
    bool operator==(const Placement&) const = default;
};

struct Category
{
    Placement placement;
    bool registered = false;
};

struct PageMetadata
{
    Placement placement;
    std::string category;
    std::string summary;
    bool operator==(const PageMetadata&) const = default;
};

using Contents = std::shared_ptr<std::vector<Control>>;

struct Page
{
    Page(std::string ownerId, std::string pageId, PageMetadata description)
        : owner(std::move(ownerId)), id(std::move(pageId)), metadata(std::move(description))
    {}

    const std::string owner;
    const std::string id;
    const PageMetadata metadata;
    abi::ClientHandle client = 0;
    abi::PageHandle handle = 0;
    // Only the renderer mutates the values in a published contents object.
    std::atomic<Contents> contents;
};

struct Client
{
    Label label;
    abi::ClientHandle handle = 0;
    bool active = false;
    std::map<std::string, Category, std::less<>> categories;
    std::map<std::string, Page, std::less<>> pages;
};

// Catalog operations use the channel's dispatch lane. Registered nodes remain
// addressable for the process lifetime because DMUI has no page unregistration.
std::map<std::string, Client, std::less<>> clients;
std::atomic<Channel*> channel = nullptr;
std::vector<std::uint64_t> routes;
abi::Api api{};
abi::Connection connection = abi::Connection::Pending;

Label ReadLabel(const DataValue& request)
{
    return {ReadText(request, "label", 255), ReadText(request, "icon", 127, true)};
}

Placement ReadPlacement(const DataValue& request)
{
    const auto order = request.find("order");
    return {ReadLabel(request), order == request.end() ? 0 : ReadInt32(*order)};
}

Client& ActiveClient(const std::string& owner)
{
    const auto found = clients.find(owner);
    if (found == clients.end() || !found->second.active)
    {
        throw std::invalid_argument("Register the Dear Modding UI client before adding categories or pages.");
    }
    return found->second;
}

void RequireConnection()
{
    if (connection == abi::Connection::Missing || connection == abi::Connection::Incompatible)
    {
        throw std::runtime_error("Dear Modding UI is unavailable.");
    }
}

void PublishEdits(Page& page, Contents contents, std::vector<DataValue> edits)
{
    extensions::Queue([page = &page, contents = std::move(contents), edits = std::move(edits)] {
        auto* owner = channel.load();
        if (owner == nullptr)
        {
            return;
        }
        owner->Dispatch([&](const DataValue&) -> DataValue {
            for (const auto& edit : edits)
            {
                if (channel.load() != owner || page->contents.load() != contents)
                {
                    break;
                }
                game_events::Host().Publish("dmui.setting.changed", {
                    {"owner", page->owner}, {"page", page->id}, {"setting", edit.at("setting")}, {"value", edit.at("value")}
                });
            }
            return nullptr;
        });
    });
}

abi::Result __cdecl DrawPage(void* data) noexcept
{
    try
    {
        auto& page = *static_cast<Page*>(data);
        if (auto contents = page.contents.load())
        {
            auto edits = DrawControls(api, page.client, *contents);
            if (!edits.empty())
            {
                PublishEdits(page, std::move(contents), std::move(edits));
            }
        }
        else
        {
            constexpr std::string_view message = "This settings page is no longer active.";
            return api.text(page.client, message.data(), message.size());
        }
        return abi::Success;
    }
    catch (const std::exception& exception)
    {
        game_events::Host().Report(exception.what());
    }
    catch (...)
    {
        game_events::Host().Report("Unknown Dear Modding UI drawing failure.");
    }
    return abi::CallbackFailed;
}

// DMUI requires both callbacks even when a client only provides settings pages.
void __cdecl OnHostReady(const abi::HostReadyInfo*, void*) noexcept {}
void __cdecl OnHostUnavailable(std::uint32_t, void*) noexcept {}

void EnrollClient(const std::string& id, Client& client)
{
    if (client.handle != 0 || connection == abi::Connection::Pending)
    {
        return;
    }
    RequireConnection();
    const abi::ClientDescriptor descriptor{
        .id = id.c_str(),
        .label = client.label.text.c_str(),
        .version = 0,
        .ready = OnHostReady,
        .unavailable = OnHostUnavailable,
        .userData = nullptr,
        .capabilities = 0,
        .icon = client.label.icon.c_str(),
        .origin = 0,
        .bridgeLabel = nullptr
    };
    Check(api.registerClient(&descriptor, &client.handle), "register client");
}

void EnrollCategory(Client& client, const std::string& id, Category& category)
{
    if (category.registered || connection == abi::Connection::Pending)
    {
        return;
    }
    const abi::CategoryDescriptor descriptor{
        id.c_str(), category.placement.label.text.c_str(), category.placement.order, 0,
        category.placement.label.icon.c_str()
    };
    Check(api.registerCategory(client.handle, &descriptor), "register category");
    category.registered = true;
}

void EnrollPage(Client& client, Page& page)
{
    if (page.handle != 0 || connection == abi::Connection::Pending)
    {
        return;
    }
    page.client = client.handle;
    const auto& description = page.metadata;
    const abi::PageDescriptor descriptor{
        page.id.c_str(), description.placement.label.text.c_str(), description.category.c_str(),
        description.summary.c_str(), description.placement.order, abi::SettingsPage, DrawPage, &page,
        description.placement.label.icon.c_str()
    };
    Check(api.registerPage(client.handle, &descriptor, &page.handle), "register page");
}

template <class Action>
bool TryEnroll(std::string_view owner, std::string_view type, std::string_view id, Action action)
{
    try
    {
        action();
        return true;
    }
    catch (const std::exception& exception)
    {
        REX::WARN("Dear Modding UI: owner '{}' could not register {} '{}': {}", owner, type, id, exception.what());
        return false;
    }
}

void Attach()
{
    if (connection != abi::Connection::Pending)
    {
        return;
    }
    connection = abi::Connect(api);
    if (connection != abi::Connection::Connected)
    {
        if (connection == abi::Connection::Incompatible)
        {
            REX::WARN("Dear Modding UI: a compatible ABI 2.2 API was not found.");
        }
        return;
    }
    REX::INFO("Dear Modding UI: connected through ABI 2.2.");
    for (auto& [owner, client] : clients)
    {
        if (!client.active || !TryEnroll(owner, "client", owner, [&] { EnrollClient(owner, client); }))
        {
            continue;
        }
        for (auto& [id, category] : client.categories)
        {
            TryEnroll(owner, "category", id, [&] { EnrollCategory(client, id, category); });
        }
        for (auto& [id, page] : client.pages)
        {
            TryEnroll(owner, "page", id, [&] { EnrollPage(client, page); });
        }
    }
}

DataValue Status(const DataValue&)
{
    switch (connection)
    {
        case abi::Connection::Pending:
            return {{"available", false}, {"state", "pending"}, {"registrationOpen", false}};
        case abi::Connection::Missing:
            return {{"available", false}, {"state", "missing"}, {"registrationOpen", false}};
        case abi::Connection::Incompatible:
            return {{"available", false}, {"state", "incompatible"}, {"registrationOpen", false}};
        case abi::Connection::Connected:
            break;
    }
    abi::HostState state{};
    api.queryState(&state);
    const auto available = state.state != 0 && state.state != abi::HostUnavailable;
    return {{"available", available}, {"state", available ? "connected" : "unavailable"},
            {"registrationOpen", state.registrationOpen != 0}, {"abi", "2.2"}};
}

DataValue RegisterClient(const DataValue& request)
{
    RequireConnection();
    const auto owner = ReadId(request, "owner");
    const auto label = ReadLabel(request);
    auto [entry, inserted] = clients.try_emplace(owner, Client{.label = label});
    auto& client = entry->second;
    if (client.label != label)
    {
        throw std::invalid_argument("This Dear Modding UI client ID already has different metadata.");
    }
    try
    {
        EnrollClient(owner, client);
        client.active = true;
    }
    catch (...)
    {
        if (inserted)
        {
            clients.erase(entry);
        }
        throw;
    }
    return true;
}

DataValue RegisterCategory(const DataValue& request)
{
    RequireConnection();
    const auto owner = ReadId(request, "owner");
    auto& client = ActiveClient(owner);
    const auto id = ReadId(request, "id");
    const auto placement = ReadPlacement(request);
    auto [entry, inserted] = client.categories.try_emplace(id, Category{placement});
    if (entry->second.placement != placement)
    {
        throw std::invalid_argument("This category ID already has different metadata.");
    }
    try
    {
        EnrollClient(owner, client);
        EnrollCategory(client, id, entry->second);
    }
    catch (...)
    {
        if (inserted)
        {
            client.categories.erase(entry);
        }
        throw;
    }
    return true;
}

DataValue RegisterPage(const DataValue& request)
{
    RequireConnection();
    const auto owner = ReadId(request, "owner");
    auto& client = ActiveClient(owner);
    const auto id = ReadId(request, "id");
    const PageMetadata metadata{ReadPlacement(request), ReadId(request, "category", true),
                                ReadText(request, "summary", 1023, true)};
    const auto category = client.categories.find(metadata.category);
    if (!metadata.category.empty() && category == client.categories.end())
    {
        throw std::invalid_argument("Register the category for this client before adding a page to it.");
    }
    const auto fields = request.find("fields");
    auto contents = std::make_shared<std::vector<Control>>();
    if (fields != request.end())
    {
        *contents = ReadControls(*fields);
    }
    auto [entry, inserted] = client.pages.try_emplace(id, owner, id, metadata);
    auto& page = entry->second;
    if (page.metadata != metadata)
    {
        throw std::invalid_argument("This page ID already has different metadata.");
    }
    auto previous = page.contents.exchange(std::move(contents));
    try
    {
        EnrollClient(owner, client);
        if (category != client.categories.end())
        {
            EnrollCategory(client, category->first, category->second);
        }
        EnrollPage(client, page);
    }
    catch (...)
    {
        if (inserted)
        {
            client.pages.erase(entry);
        }
        else
        {
            page.contents.store(std::move(previous));
        }
        throw;
    }
    return true;
}

DataValue UpdatePage(const DataValue& request)
{
    RequireConnection();
    auto& client = ActiveClient(ReadId(request, "owner"));
    const auto page = client.pages.find(ReadId(request, "id"));
    if (page == client.pages.end())
    {
        throw std::invalid_argument("This Dear Modding UI page has not been registered.");
    }
    page->second.contents.store(std::make_shared<std::vector<Control>>(ReadControls(request.at("fields"))));
    return true;
}

void ReleaseClient(Client& client)
{
    client.active = false;
    for (auto& [id, page] : client.pages)
    {
        page.contents.store(nullptr);
    }
    std::erase_if(client.pages, [](const auto& page) { return page.second.handle == 0; });
    std::erase_if(client.categories, [](const auto& category) { return !category.second.registered; });
}

DataValue Release(const DataValue& request)
{
    const auto found = clients.find(ReadId(request, "owner"));
    if (found != clients.end())
    {
        ReleaseClient(found->second);
        if (found->second.handle == 0)
        {
            clients.erase(found);
        }
    }
    return true;
}

void OnMessage(game_events::Runtime&, const game_events::Message& message)
{
    if (message.type != F4SE::MessagingInterface::kPostPostLoad)
    {
        return;
    }
    if (auto* owner = channel.load())
    {
        owner->Dispatch([&](const DataValue&) -> DataValue {
            if (channel.load() == owner)
            {
                Attach();
            }
            return nullptr;
        });
    }
}

void Start(Channel& owner, const std::filesystem::path&)
{
    channel = &owner;
    routes.reserve(6);
    routes.push_back(owner.Add("dmui.status", Status));
    routes.push_back(owner.Add("dmui.client.register", RegisterClient));
    routes.push_back(owner.Add("dmui.category.register", RegisterCategory));
    routes.push_back(owner.Add("dmui.page.register", RegisterPage));
    routes.push_back(owner.Add("dmui.page.update", UpdatePage));
    routes.push_back(owner.Add("dmui.client.release", Release));
}

void Stop()
{
    if (auto* owner = channel.exchange(nullptr))
    {
        for (const auto route : routes)
        {
            owner->Remove(route);
        }
        routes.clear();
        owner->Dispatch([](const DataValue&) -> DataValue {
            for (auto& [id, client] : clients)
            {
                ReleaseClient(client);
            }
            std::erase_if(clients, [](const auto& client) { return client.second.handle == 0; });
            return nullptr;
        });
    }
}

const ComponentRegistration component({"ui.dear_modding", Start, Stop});
const game_events::AdapterRegistration adapter({"ui.dear_modding", OnMessage, [] {}});
}
}
