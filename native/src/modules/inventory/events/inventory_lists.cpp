#include "inventory_lists.h"
#include <RE/Fallout.h>

namespace f4forge::game_events {
namespace {

using Event = RE::BGSInventoryListEvent::Event;

class InventorySink final : public RE::BSTEventSink<Event> {
public:
    RE::BSEventNotifyControl ProcessEvent(const Event& event, RE::BSTEventSource<Event>*) override
    {
        Host().Invoke([&] {
            const auto owner = event.owner.get();
            InventoryChanged(Host(), {
                owner ? owner->GetFormID() : 0,
                event.changeType.underlying(),
                event.objAffected != nullptr ? event.objAffected->GetFormID() : 0,
                event.count,
                event.stackID});
        });
        return RE::BSEventNotifyControl::kContinue;
    }
};

// Every inventory list is its own event source. Only the player's list is observed;
// a load or new game can replace it, so the sink moves to the current list.
InventorySink sink;
std::mutex listMutex;
RE::BGSInventoryList* list = nullptr;

RE::BGSInventoryList* PlayerList()
{
    const auto* player = RE::PlayerCharacter::GetSingleton();
    return player != nullptr ? player->inventoryList : nullptr;
}

void DetachLocked()
{
    // A replaced list may already be destroyed: unregister only from the list the
    // player still owns.
    if (list != nullptr && list == PlayerList()) {
        list->UnregisterSink(&sink);
    }
    list = nullptr;
}

void Detach()
{
    std::lock_guard lock(listMutex);
    DetachLocked();
}

void Attach()
{
    std::lock_guard lock(listMutex);
    auto* current = PlayerList();
    if (current == list) {
        return;
    }
    DetachLocked();
    if (current != nullptr) {
        current->RegisterSink(&sink);
        list = current;
    }
}

const AdapterRegistration adapter({"inventory_lists", [](Runtime& runtime, const Message& message) {
    if (!runtime.DataReady() || message.Is(MessageType::PreLoadGame)) {
        Detach();
        return;
    }
    Attach();
}, Detach});

}
}
