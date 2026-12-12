#include "inventory_lists.h"
#include <RE/Fallout.h>
#include <atomic>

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

// F4SE messages do not cover every way the player's list appears:
// - entering the world without a load or new game, for example with `coc` from the main
//   menu, sends no message, so a player cell change also moves the sink;
// - the engine creates the player's list lazily, on the first change to an empty
//   inventory, so a container change of the player also moves the sink. The change that
//   creates the list is reported only as a container change.
// A list may be replaced while a save loads, so these triggers wait for PostLoadGame.
std::atomic<bool> loading = false;

class PlayerCellSink final : public RE::BSTEventSink<RE::BGSActorCellEvent> {
public:
    RE::BSEventNotifyControl ProcessEvent(const RE::BGSActorCellEvent& event, RE::BSTEventSource<RE::BGSActorCellEvent>*) override
    {
        Host().Invoke([&] {
            if (!loading && event.flags == RE::BGSActorCellEvent::CellFlag::kEnter) {
                Attach();
            }
        });
        return RE::BSEventNotifyControl::kContinue;
    }
};

class PlayerContainerSink final : public RE::BSTEventSink<RE::TESContainerChangedEvent> {
public:
    RE::BSEventNotifyControl ProcessEvent(const RE::TESContainerChangedEvent& event, RE::BSTEventSource<RE::TESContainerChangedEvent>*) override
    {
        Host().Invoke([&] {
            const auto* player = RE::PlayerCharacter::GetSingleton();
            const auto playerId = player != nullptr ? player->GetFormID() : 0;
            if (!loading && playerId != 0 &&
                (event.newContainerFormID == playerId || event.oldContainerFormID == playerId)) {
                Attach();
            }
        });
        return RE::BSEventNotifyControl::kContinue;
    }
};

PlayerCellSink cellSink;
PlayerContainerSink containerSink;
// Separate from listMutex: a trigger callback takes listMutex while the engine holds the
// trigger's source, so trigger sources are never unregistered under listMutex.
std::mutex triggerMutex;
RE::BSTEventSource<RE::BGSActorCellEvent>* cellSource = nullptr;
RE::BSTEventSource<RE::TESContainerChangedEvent>* containerSource = nullptr;

void WatchTriggers()
{
    std::lock_guard lock(triggerMutex);
    if (cellSource == nullptr) {
        if (auto* player = RE::PlayerCharacter::GetSingleton(); player != nullptr) {
            cellSource = static_cast<RE::BSTEventSource<RE::BGSActorCellEvent>*>(player);
            cellSource->RegisterSink(&cellSink);
        }
    }
    if (containerSource == nullptr) {
        containerSource = RE::TESContainerChangedEvent::GetEventSource();
        if (containerSource != nullptr) {
            containerSource->RegisterSink(&containerSink);
        }
    }
}

void StopWatchingTriggers()
{
    std::lock_guard lock(triggerMutex);
    if (cellSource != nullptr) {
        cellSource->UnregisterSink(&cellSink);
        cellSource = nullptr;
    }
    if (containerSource != nullptr) {
        containerSource->UnregisterSink(&containerSink);
        containerSource = nullptr;
    }
}

void Stop()
{
    StopWatchingTriggers();
    Detach();
    loading = false;
}

const AdapterRegistration adapter({"inventory_lists", [](Runtime& runtime, const Message& message) {
    if (!runtime.DataReady()) {
        Stop();
        return;
    }
    if (message.Is(MessageType::PreLoadGame)) {
        loading = true;
        Detach();
        return;
    }
    if (message.Is(MessageType::PostLoadGame) || message.Is(MessageType::NewGame)) {
        loading = false;
    }
    WatchTriggers();
    Attach();
}, Stop});

}
}
