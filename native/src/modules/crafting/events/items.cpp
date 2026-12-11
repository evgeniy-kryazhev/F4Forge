#include "items.h"
#include <RE/Fallout.h>

namespace f4forge::game_events {
namespace {

using Event = RE::ItemCrafted::Event;

class CraftSink final : public RE::BSTEventSink<Event> {
public:
    RE::BSEventNotifyControl ProcessEvent(const Event& event, RE::BSTEventSource<Event>*) override
    {
        Host().Invoke([&] {
            const auto* created = event.recipe != nullptr ? event.recipe->GetCreatedItem() : nullptr;
            ItemCrafted(Host(), {
                event.workbench != nullptr ? event.workbench->GetFormID() : 0,
                event.recipe != nullptr ? event.recipe->GetFormID() : 0,
                created != nullptr ? created->GetFormID() : 0});
        });
        return RE::BSEventNotifyControl::kContinue;
    }
};

// The engine owns the crafting source; it is only reachable through these functions.
CraftSink sink;
std::mutex sinkMutex;
bool registered = false;

void Detach()
{
    std::lock_guard lock(sinkMutex);
    if (registered) {
        RE::ItemCrafted::UnregisterSink(&sink);
        registered = false;
    }
}

const AdapterRegistration adapter({"crafting", [](Runtime& runtime, const Message&) {
    if (!runtime.DataReady()) {
        Detach();
        return;
    }
    std::lock_guard lock(sinkMutex);
    if (!registered) {
        RE::ItemCrafted::RegisterSink(&sink);
        registered = true;
    }
}, Detach});

}
}
