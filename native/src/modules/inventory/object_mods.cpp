#include "item_mod_routes.h"
#include "mod_instances.h"
#include "stacks.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

// Attach slots of the base item. Only weapons and armor declare attach parents.
void AddBaseAttachParents(const RE::TESBoundObject& item, std::vector<std::uint16_t>& parents)
{
    const RE::BGSAttachParentArray* array = nullptr;
    if (const auto* weapon = item.As<RE::TESObjectWEAP>()) {
        array = &weapon->attachParents;
    } else if (const auto* armor = item.As<RE::TESObjectARMO>()) {
        array = &armor->attachParents;
    }
    if (array == nullptr) {
        return;
    }
    for (std::uint32_t index = 0; index < array->size; ++index) {
        parents.push_back(array->array[index].keywordIndex);
    }
}

AttachFacts ReadAttachFacts(Channel& channel, const DataValue& arguments, const InventoryStack& stack, std::uint32_t modFormId)
{
    const auto target = ResolveTarget(channel, arguments);
    const auto& mod = RequireObjectMod(modFormId);
    const auto* modType = RE::TESForm::GetFormTypeString(mod.targetFormType.get());
    const auto* itemType = target.item->GetFormTypeString();

    AttachFacts facts;
    facts.modTargetType = modType != nullptr ? modType : "";
    facts.itemType = itemType != nullptr ? itemType : "";
    facts.attachPoint = mod.attachPoint.keywordIndex;
    AddBaseAttachParents(*target.item, facts.attachParents);
    // Attached modifications provide further slots for their children.
    for (const auto& attached : stack.state.mods) {
        const auto* parent = RE::TESForm::GetFormByID<ObjectMod>(attached.modFormId);
        if (parent == nullptr) {
            continue;
        }
        for (std::uint32_t index = 0; index < parent->attachParents.size; ++index) {
            facts.attachParents.push_back(parent->attachParents.array[index].keywordIndex);
        }
    }
    return facts;
}

bool ModifyStack(Channel& channel, const DataValue& arguments, const ItemInstance& instance, const ModRequest& request, bool attach)
{
    const auto target = ResolveTarget(channel, arguments);
    auto& mod = RequireObjectMod(request.modFormId);
    MatchStack match(instance);
    bool success = false;
    // -1 lets the engine choose the slot.
    const auto slot = request.attachIndex ? static_cast<std::int8_t>(*request.attachIndex) : std::int8_t{-1};
    // The constructor installs the game's vtable, so the engine runs its own WriteDataImpl.
    RE::BGSInventoryItem::ModifyModDataFunctor write(&mod, slot, attach, &success);
    target.owner->FindAndWriteStackDataForInventoryItem(target.item, match, write);
    if (!match.Matched()) {
        throw std::runtime_error("The inventory item changed. Read the inventory again.");
    }
    return success;
}

// Unequips and re-equips the changed stack so the actor's equipped instance and 3D
// pick up the new modifications. Needs in-game verification for weapons and armor.
void RefreshEquipped(Channel& channel, const DataValue& arguments, const InventoryStack& stack)
{
    const auto target = ResolveTarget(channel, arguments);
    auto* actor = target.owner->As<RE::Actor>();
    auto* equipManager = RE::ActorEquipManager::GetSingleton();
    if (actor == nullptr || equipManager == nullptr) {
        return;
    }
    const auto item = FindItem(*target.owner, target.item);
    if (!item) {
        return;
    }
    const RE::BGSObjectInstance object(target.item, item->GetInstanceData(stack.stackIndex));
    constexpr bool queueEquip = false;
    constexpr bool forceEquip = false;
    constexpr bool playSounds = false;
    constexpr bool applyNow = true;
    equipManager->UnequipObject(actor, &object, 1, nullptr, stack.stackIndex, queueEquip, forceEquip, playSounds, applyNow, nullptr);
    equipManager->EquipObject(actor, object, stack.stackIndex, 1, nullptr, queueEquip, forceEquip, playSounds, applyNow, false);
}

ItemModBackend Engine(Channel& channel)
{
    ItemModBackend backend;
    backend.stacks = [&channel](const DataValue& arguments) { return ReadStacks(channel, arguments); };
    backend.modify = [&channel](const DataValue& arguments, const ItemInstance& instance, const ModRequest& mod, bool attach) {
        return ModifyStack(channel, arguments, instance, mod, attach);
    };
    backend.attachFacts = [&channel](const DataValue& arguments, const InventoryStack& stack, std::uint32_t modFormId) {
        return ReadAttachFacts(channel, arguments, stack, modFormId);
    };
    backend.refreshEquipped = [&channel](const DataValue& arguments, const InventoryStack& stack) {
        RefreshEquipped(channel, arguments, stack);
    };
    return backend;
}

std::unique_ptr<ItemModRoutes> routes;
const ComponentRegistration component({"inventory.object_mods",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ItemModRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
