#include "equipment.h"
#include <RE/Fallout.h>

namespace f4forge::game_events {
namespace {

using Event = RE::ActorEquipManagerEvent::Event;

// ActorEquipManager publishes equip changes with the affected stack. TESEquipEvent
// has no event source in CommonLib and carries no stack information.
class EquipSink final : public RE::BSTEventSink<Event> {
public:
    RE::BSEventNotifyControl ProcessEvent(const Event& event, RE::BSTEventSource<Event>*) override
    {
        Host().Invoke([&] {
            const auto* item = event.itemAffected != nullptr ? event.itemAffected->object : nullptr;
            ActorEquipChanged(Host(), {
                event.actorAffected != nullptr ? event.actorAffected->GetFormID() : 0,
                item != nullptr ? item->GetFormID() : 0,
                event.stackID,
                event.changeType == RE::ActorEquipManagerEvent::Type::kEquip});
        });
        return RE::BSEventNotifyControl::kContinue;
    }
};

EquipSink sink;
std::mutex sourceMutex;
RE::BSTEventSource<Event>* source = nullptr;

void Detach()
{
    std::lock_guard lock(sourceMutex);
    if (source != nullptr) {
        source->UnregisterSink(&sink);
        source = nullptr;
    }
}

const AdapterRegistration adapter({"equipment", [](Runtime& runtime, const Message&) {
    if (!runtime.DataReady()) {
        Detach();
        return;
    }
    std::lock_guard lock(sourceMutex);
    if (source == nullptr) {
        source = RE::ActorEquipManager::GetSingleton();
        if (source != nullptr) {
            source->RegisterSink(&sink);
        }
    }
}, Detach});

}
}
