#include "stack_detail_routes.h"
#include "stack_writes.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

using StackFlag = Stack::Flag;
using TypeValueArray = RE::BSScrapArray<RE::BSTTuple<std::uint32_t, float>>;

[[noreturn]] void ThrowChanged()
{
    throw std::runtime_error("The inventory item changed. Read the inventory again.");
}

// A copy of the descriptor's inventory item and its stack, re-checked against the
// fingerprint. The copy holds references to the engine's stacks, so the stack stays
// valid while the copy lives.
struct LocatedStack {
    RE::NiPointer<RE::TESObjectREFR> owner;
    RE::BGSInventoryItem item;
    Stack* stack = nullptr;
};

LocatedStack Locate(Channel& channel, const DataValue& arguments, const ItemInstance& instance)
{
    auto target = ResolveTarget(channel, arguments);
    auto item = FindItem(*target.owner, target.item);
    // GetStackByID does not check bounds, so the index is checked against the stack count first.
    if (!item || instance.stackIndex >= static_cast<std::uint64_t>(item->GetStackCount())) {
        ThrowChanged();
    }
    auto* stack = item->GetStackByID(instance.stackIndex);
    if (stack == nullptr || Fingerprint(StateOf(*stack)) != instance.fingerprint) {
        ThrowChanged();
    }
    return {std::move(target.owner), *item, stack};
}

TypedValues ToTypedValues(const TypeValueArray& values)
{
    TypedValues result;
    for (const auto& value : values) {
        result.push_back({value.first, value.second});
    }
    return result;
}

// Sets or clears the engine's equip lock on the stack it is given.
class SetEquipStateLock final : public StackWriter {
public:
    explicit SetEquipStateLock(bool locked) : locked_(locked)
    {
        // The lock applies to the whole stack, so its items are not split off.
        shouldSplitStacks = false;
    }

    void WriteDataImpl(RE::TESBoundObject&, Stack& stack) override
    {
        if (locked_) {
            stack.flags.set(StackFlag::kEquipStateLocked);
        } else {
            stack.flags.reset(StackFlag::kEquipStateLocked);
        }
        written_ = true;
    }

    bool Written() const noexcept { return written_; }

private:
    bool locked_;
    bool written_ = false;
};

// Writes to the descriptor's stack of the live item. A stack with extra data is
// matched by that list, which follows the stack even if the engine reorders stacks;
// a stack without extra data is matched by position and fingerprint.
template<class Writer>
void WriteStack(const LocatedStack& located, const ItemInstance& instance, Writer& writer)
{
    auto* item = LiveItem(*located.owner, located.item.object);
    if (item == nullptr) {
        ThrowChanged();
    }
    // The engine does not merge the written stack, so the descriptor stays valid.
    constexpr bool manualMerge = true;
    const auto owner = located.owner->GetHandle();
    bool matched = false;
    if (located.stack->extra != nullptr) {
        StackWithExtraData match(*located.stack);
        item->FindAndWriteStackData(match, writer.Engine(), manualMerge, owner);
        matched = match.Matched();
    } else {
        StackAtPosition match(instance);
        item->FindAndWriteStackData(match, writer.Engine(), manualMerge, owner);
        matched = match.Matched();
    }
    if (!matched || !writer.Written()) {
        ThrowChanged();
    }
}

StackDetailBackend Engine(Channel& channel)
{
    StackDetailBackend backend;
    backend.stacks = [&channel](const DataValue& arguments) { return ReadStacks(channel, arguments); };
    backend.status = [&channel](const DataValue& arguments, const ItemInstance& instance) {
        auto located = Locate(channel, arguments, instance);
        const auto* name = located.item.GetDisplayFullName(located.stack->extra.get());
        StackStatus status;
        status.equipped = located.item.IsEquipped(instance.stackIndex);
        status.equipStateLocked = located.stack->flags.any(StackFlag::kEquipStateLocked);
        status.temporary = located.stack->flags.any(StackFlag::kTemporary);
        status.displayName = name != nullptr ? name : "";
        return status;
    };
    backend.setEquipLocked = [&channel](const DataValue& arguments, const ItemInstance& instance, bool locked) {
        const auto located = Locate(channel, arguments, instance);
        SetEquipStateLock writer(locked);
        WriteStack(located, instance, writer);
    };
    backend.adjustedWeight = [&channel](const DataValue& arguments, const ItemInstance& instance) {
        auto located = Locate(channel, arguments, instance);
        AdjustedWeight weight;
        weight.baseWeight = RE::TESWeightForm::GetFormWeight(located.item.object, located.item.GetInstanceData(instance.stackIndex));
        weight.weight = located.owner->AdjustItemWeight(*located.item.object, *located.stack, weight.baseWeight, &weight.wholeStack);
        return weight;
    };
    backend.damageTypes = [&channel](const DataValue& arguments, const ItemInstance& instance) {
        const auto located = Locate(channel, arguments, instance);
        TypeValueArray values;
        RE::PipboyInventoryUtils::FillDamageTypeInfo(located.item, located.stack, values);
        return ToTypedValues(values);
    };
    backend.resistances = [&channel](const DataValue& arguments, const ItemInstance& instance, float scale) {
        const auto located = Locate(channel, arguments, instance);
        TypeValueArray values;
        RE::PipboyInventoryUtils::FillResistTypeInfo(located.item, located.stack, values, scale);
        return ToTypedValues(values);
    };
    return backend;
}

std::unique_ptr<StackDetailRoutes> routes;
const ComponentRegistration component({"inventory.stack_details",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<StackDetailRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
