#pragma once

#include "../inventory/stacks.h"

// Engine helpers that equip, unequip and drop one exact inventory stack of an actor.
namespace f4forge::actors {

inline RE::Actor& RequireActor(RE::TESObjectREFR& owner)
{
    auto* actor = owner.As<RE::Actor>();
    if (actor == nullptr) {
        throw std::invalid_argument("The inventory owner is not an actor: " + std::to_string(owner.GetFormID()));
    }
    return *actor;
}

// The item and its instance data (modifications) as stored in the given stack.
inline RE::BGSObjectInstance StackObject(RE::TESObjectREFR& owner, RE::TESBoundObject& item, std::uint32_t stackIndex)
{
    const auto copy = inventory::FindItem(owner, &item);
    if (!copy || inventory::StackAt(*copy, stackIndex) == nullptr) {
        throw std::runtime_error("The inventory item changed. Read the inventory again.");
    }
    return RE::BGSObjectInstance(&item, copy->GetInstanceData(stackIndex));
}

// Equips immediately, without queueing, so the result is known when the call returns.
inline bool EquipStack(RE::Actor& actor, RE::TESBoundObject& item, std::uint32_t stackIndex, std::uint32_t count, bool playSounds)
{
    auto* manager = RE::ActorEquipManager::GetSingleton();
    if (manager == nullptr) {
        throw std::runtime_error("The equip manager is unavailable.");
    }
    const auto object = StackObject(actor, item, stackIndex);
    constexpr bool queueEquip = false;
    constexpr bool forceEquip = false;
    constexpr bool applyNow = true;
    constexpr bool locked = false;
    return manager->EquipObject(&actor, object, stackIndex, count, nullptr, queueEquip, forceEquip, playSounds, applyNow, locked);
}

// Unequips immediately, without queueing.
inline bool UnequipStack(RE::Actor& actor, RE::TESBoundObject& item, std::uint32_t stackIndex, std::uint32_t count, bool playSounds)
{
    auto* manager = RE::ActorEquipManager::GetSingleton();
    if (manager == nullptr) {
        throw std::runtime_error("The equip manager is unavailable.");
    }
    const auto object = StackObject(actor, item, stackIndex);
    constexpr bool queueEquip = false;
    constexpr bool forceEquip = false;
    constexpr bool applyNow = true;
    return manager->UnequipObject(&actor, &object, count, nullptr, stackIndex, queueEquip, forceEquip, playSounds, applyNow, nullptr);
}

}
