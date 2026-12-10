#include "../extensions/transport.h"
#include "PrismaUI_F4_API.h"
#include "cleanup.h"
#include "components.h"
#include "view_slots.h"
#include <exception>

namespace f4forge::prisma_ui
{
namespace
{
using Api = PRISMA_UI_API::IVPrismaUI2;
struct View
{
    PrismaView handle = 0;
    std::string scope;
    bool ready = false;
    std::size_t slot = 0;
};

void RegisterListener(const View& view);

Api* api = nullptr;
std::atomic<Channel*> channel = nullptr;
std::vector<std::uint64_t> routes;
constexpr std::size_t MaxViews = 256;
ViewSlots<View, MaxViews> slots;

template <class Deliver>
void QueueCallback(std::size_t slot, std::weak_ptr<View> target, Deliver deliver)
{
    extensions::Queue([slot, target = std::move(target), deliver = std::move(deliver)] {
        auto* owner = channel.load();
        if (owner == nullptr)
        {
            return;
        }
        owner->Dispatch([&](const DataValue&) -> DataValue {
            if (const auto view = target.lock(); channel.load() == owner && view && slots.IsLive(slot, view))
            {
                deliver(*view);
            }
            return nullptr;
        });
    });
}

template <std::size_t Index> void Message(const char* value) noexcept
{
    try
    {
        auto target = slots.Capture(Index);
        if (!target.expired())
        {
            QueueCallback(Index, std::move(target), [copy = std::string(value != nullptr ? value : "")](const View& view) {
                game_events::Host().Publish("prisma.message", {{"scope", view.scope}, {"message", copy}});
            });
        }
    }
    catch (...)
    {
        game_events::Host().Report("Cannot deliver a Prisma UI message.");
    }
}

template <std::size_t Index> void Ready(PrismaView handle) noexcept
{
    try
    {
        auto target = slots.Capture(Index);
        if (handle != 0 && !target.expired())
        {
            QueueCallback(Index, std::move(target), [handle](View& view) {
                if (view.handle == handle)
                {
                    RegisterListener(view);
                    view.ready = true;
                    game_events::Host().Publish("prisma.ready", {{"scope", view.scope}});
                }
            });
        }
    }
    catch (...)
    {
        game_events::Host().Report("Cannot deliver Prisma UI readiness.");
    }
}

template <std::size_t... Indices> constexpr auto MessageCallbacks(std::index_sequence<Indices...>)
{
    return std::array<PRISMA_UI_API::JSListenerCallback, sizeof...(Indices)>{&Message<Indices>...};
}
template <std::size_t... Indices> constexpr auto ReadyCallbacks(std::index_sequence<Indices...>)
{
    return std::array<PRISMA_UI_API::OnDomReadyCallback, sizeof...(Indices)>{&Ready<Indices>...};
}
constexpr auto messages = MessageCallbacks(std::make_index_sequence<MaxViews>{});
constexpr auto readiness = ReadyCallbacks(std::make_index_sequence<MaxViews>{});

void RegisterListener(const View& view)
{
    api->RegisterJSListener(view.handle, "f4forge", messages[view.slot]);
}

void ScheduleDestructions()
{
    std::exception_ptr failure;
    for (std::size_t slot = 0; slot < MaxViews; ++slot)
    {
        const auto handle = slots.TakePending(slot);
        if (handle == 0)
        {
            continue;
        }
        try
        {
            const auto* tasks = F4SE::GetTaskInterface();
            if (tasks == nullptr)
            {
                throw std::runtime_error("F4SE task interface is unavailable for Prisma destruction.");
            }
            QueueDestruction(api, handle, [tasks, slot](auto cleanup) {
                tasks->AddTask([slot, cleanup = std::move(cleanup)]() noexcept {
                    try
                    {
                        slots.DestroyQueued(slot, cleanup);
                    }
                    catch (...)
                    {
                        game_events::Host().Report("Cannot finish Prisma UI destruction.");
                    }
                });
            });
        }
        catch (...)
        {
            slots.Retry(slot);
            if (!failure)
            {
                failure = std::current_exception();
            }
        }
    }
    if (failure)
    {
        std::rethrow_exception(failure);
    }
}

Api* FindApi()
{
    if (api == nullptr)
    {
        api = PRISMA_UI_API::RequestPluginAPI<Api>();
    }
    return api;
}

void Start(Channel& owner, const std::filesystem::path&)
{
    channel = &owner;
    routes.push_back(owner.Add("prisma.available", [](const DataValue&) -> DataValue {
        extensions::RequireGameThread();
        return FindApi() != nullptr;
    }));
    routes.push_back(owner.Add("prisma.create", [](const DataValue& request) -> DataValue {
        extensions::RequireGameThread();
        if (FindApi() == nullptr)
        {
            throw std::runtime_error("PrismaUI_F4 API v2 is unavailable.");
        }
        const auto scope = request.at("scope").get<std::string>();
        const auto path = request.at("path").get<std::string>();
        if (scope.empty() || path.empty() || path.find("..") != std::string::npos ||
            path.find(':') != std::string::npos)
        {
            throw std::invalid_argument("Expected an owned scope and a relative Prisma view path.");
        }
        if (F4SE::GetTaskInterface() == nullptr)
        {
            throw std::runtime_error("F4SE task interface is unavailable for Prisma callbacks.");
        }
        ScheduleDestructions();
        // Prepare all allocating view state before calling the renderer.
        auto view = std::make_shared<View>();
        view->scope = scope;
        slots.Create(view, [&path](std::size_t slot) noexcept {
            return api->CreateView(path.c_str(), readiness[slot]);
        });
        if (!api->IsValid(view->handle))
        {
            slots.Retire(view->slot);
            ScheduleDestructions();
            throw std::runtime_error("Prisma UI did not register the created view.");
        }
        api->Hide(view->handle);
        return true;
    }));
    routes.push_back(owner.Add("prisma.update", [](const DataValue& request) -> DataValue {
        extensions::RequireGameThread();
        const auto view = slots.Find(request.at("scope").get<std::string>());
        if (!view)
        {
            throw std::runtime_error("Prisma view has closed.");
        }
        const auto handle = view->handle;
        const auto operation = request.at("operation").get<std::string>();
        if (operation == "show")
        {
            api->Show(handle);
            if (!api->Focus(handle, true))
            {
                api->Hide(handle);
                throw std::runtime_error("Prisma UI refused focus.");
            }
        }
        else if (operation == "hide")
        {
            api->Unfocus(handle);
            api->Hide(handle);
        }
        else if (operation == "send")
        {
            if (!view->ready)
            {
                throw std::runtime_error("Prisma DOM is not ready.");
            }
            const auto message = request.at("message").get<std::string>();
            api->InteropCall(handle, "f4forgeReceive", message.c_str());
        }
        else if (operation == "ready")
        {
            return view->ready;
        }
        else
        {
            throw std::invalid_argument("Unknown Prisma view operation.");
        }
        return true;
    }));
    routes.push_back(owner.Add("prisma.release", [](const DataValue& request) -> DataValue {
        if (const auto view = slots.Find(request.at("scope").get<std::string>()))
        {
            slots.Retire(view->slot);
        }
        ScheduleDestructions();
        return true;
    }));
}

void Stop()
{
    auto* owner = channel.exchange(nullptr);
    if (owner == nullptr)
    {
        return;
    }
    for (const auto route : routes)
    {
        owner->Remove(route);
    }
    routes.clear();
    try
    {
        owner->Dispatch([](const DataValue&) -> DataValue {
            slots.RetireAll();
            ScheduleDestructions();
            return nullptr;
        });
    }
    catch (const std::exception& exception)
    {
        game_events::Host().Report(exception.what());
        throw;
    }
}

const ComponentRegistration component({"prisma.ui", Start, Stop});
} // namespace
} // namespace f4forge::prisma_ui
