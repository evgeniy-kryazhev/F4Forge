#include "list_routes.h"
#include "stack_writes.h"
#include "components.h"

namespace f4forge::inventory {
namespace {

RE::BGSInventoryList& RequireList(RE::TESObjectREFR& owner)
{
    if (owner.inventoryList == nullptr) {
        throw std::invalid_argument("The inventory owner has no inventory list. Create one first.");
    }
    return *owner.inventoryList;
}

// Clearing or destroying a list bypasses the equip manager and the container menu,
// so it is limited to containers that are not open in a menu.
void RequireClosedContainer(RE::TESObjectREFR& owner)
{
    if (owner.As<RE::Actor>() != nullptr) {
        throw std::invalid_argument("Actor inventory lists cannot be cleared or destroyed; use ResetInventory instead.");
    }
    const auto* ui = RE::UI::GetSingleton();
    if (ui != nullptr && ui->GetMenuOpen<RE::ContainerMenu>()) {
        throw std::invalid_argument("Close the container menu before clearing or destroying an inventory list.");
    }
}

// The default contents of a container or actor base form, or of a reference's base object.
const RE::TESContainer& SourceContainer(std::uint32_t sourceFormId)
{
    auto* form = RE::TESForm::GetFormByID(sourceFormId);
    const auto* reference = form != nullptr ? form->As<RE::TESObjectREFR>() : nullptr;
    const auto* source = reference != nullptr ? reference->GetObjectReference() : form;
    const auto* container = source != nullptr ? source->As<RE::TESContainer>() : nullptr;
    if (container == nullptr) {
        throw std::invalid_argument("The source form does not have container contents: " + std::to_string(sourceFormId));
    }
    return *container;
}

// Matches the stack at a position with the engine's stack ID rule and records the match.
class StackAtIndex final : public RE::BGSInventoryItem::CheckStackIDFunctor {
public:
    explicit StackAtIndex(std::uint32_t index) : CheckStackIDFunctor(index)
    {
    }

    bool CompareData(const Stack& stack) override
    {
        const bool match = CheckStackIDFunctor::CompareData(stack);
        matched_ = matched_ || match;
        return match;
    }

    bool Matched() const noexcept { return matched_; }

private:
    bool matched_ = false;
};

std::uint32_t StackCount(RE::TESObjectREFR& owner, const RE::TESBoundObject* object)
{
    auto* item = LiveItem(owner, object);
    return item != nullptr ? static_cast<std::uint32_t>(item->GetStackCount()) : 0U;
}

// Copies the stacks of one item while ForEachStack visits them under the list lock;
// the stack states and details are read after the lock is released.
InventoryStacks ItemStacks(RE::TESObjectREFR& owner, const RE::TESBoundObject* object)
{
    auto* list = owner.inventoryList;
    if (list == nullptr) {
        return {};
    }
    std::optional<RE::BGSInventoryItem> copy;
    std::vector<RE::BSTSmartPointer<Stack>> visited;
    {
        const RE::BSAutoReadLock lock(list->rwLock);
        list->ForEachStack(
            [object, &copy](RE::BGSInventoryItem& item) {
                if (item.object != object) {
                    return false;
                }
                copy = item;
                return true;
            },
            [&visited](RE::BGSInventoryItem&, Stack& stack) {
                visited.emplace_back(&stack);
                return true;
            });
    }
    InventoryStacks stacks;
    for (std::uint32_t index = 0; index < visited.size(); ++index) {
        stacks.push_back({object->GetFormID(), index, StateOf(*visited[index]),
            [item = *copy, index] { return StackDetails(item, index); }});
    }
    return stacks;
}

ListBackend Engine(Channel& channel)
{
    ListBackend backend;
    backend.entry = [&channel](const DataValue& arguments) {
        const auto target = ResolveTarget(channel, arguments);
        ListEntry entry;
        entry.objectCount = target.owner->GetInventoryObjectCount(target.item);
        auto* list = target.owner->inventoryList;
        if (list == nullptr) {
            return entry;
        }
        entry.listCount = list->GetItemCount(target.item);
        // The engine's index is confirmed under the lock before it is reported.
        const auto index = list->FindItemIndex(target.item);
        const RE::BSAutoReadLock lock(list->rwLock);
        if (index < list->data.size() && list->data[index].object == target.item) {
            entry.index = index;
        }
        return entry;
    };
    backend.stacks = [&channel](const DataValue& arguments) { return ReadStacks(channel, arguments); };
    backend.itemStacks = [&channel](const DataValue& arguments) {
        const auto target = ResolveTarget(channel, arguments);
        return ItemStacks(*target.owner, target.item);
    };
    backend.add = [&channel](const DataValue& arguments, std::int32_t count) {
        const auto target = ResolveTarget(channel, arguments);
        RequireList(*target.owner).AddItem2(target.item, static_cast<std::uint32_t>(count));
    };
    backend.remove = [&channel](const DataValue& arguments, std::int32_t count) {
        const auto target = ResolveTarget(channel, arguments);
        RequireList(*target.owner).RemoveItem1(target.item, static_cast<std::uint32_t>(count));
    };
    backend.removeFromStack = [&channel](const DataValue& arguments, const ItemInstance& instance, std::int32_t count) {
        const auto target = ResolveTarget(channel, arguments);
        RequireList(*target.owner).RemoveItem1(target.item, instance.stackIndex, static_cast<std::uint32_t>(count));
    };
    backend.clear = [&channel](const DataValue& arguments) {
        const auto owner = ResolveOwner(channel, arguments);
        RequireClosedContainer(*owner);
        RequireList(*owner).Clear();
    };
    backend.fill = [&channel](const DataValue& arguments, std::uint32_t sourceFormId) {
        const auto owner = ResolveOwner(channel, arguments);
        const auto& source = SourceContainer(sourceFormId);
        RequireList(*owner).BuildFromContainer(&source);
    };
    backend.create = [&channel](const DataValue& arguments) {
        const auto owner = ResolveOwner(channel, arguments);
        if (owner->inventoryList != nullptr) {
            return false;
        }
        owner->CreateInventoryList(owner->GetObjectReference()->As<RE::TESContainer>());
        return owner->inventoryList != nullptr;
    };
    backend.destroy = [&channel](const DataValue& arguments) {
        const auto owner = ResolveOwner(channel, arguments);
        if (owner->inventoryList == nullptr) {
            return false;
        }
        RequireClosedContainer(*owner);
        owner->DestroyInventoryList();
        return true;
    };
    backend.setAllHealth = [&channel](const DataValue& arguments, float health) {
        const auto target = ResolveTarget(channel, arguments);
        auto* list = target.owner->inventoryList;
        if (list == nullptr) {
            return 0U;
        }
        // The engine writes only the first matching stack of an item, so each stack
        // is written by its position. Whole stacks change, so their items are not split
        // off. The engine functor carries its own virtual table.
        RE::BGSInventoryItem::SetHealthFunctor write(health);
        write.shouldSplitStacks = false;
        std::uint32_t written = 0;
        for (std::uint32_t index = 0; index < StackCount(*target.owner, target.item); ++index) {
            StackAtIndex match(index);
            list->FindAndWriteStackDataForItem(target.item, match, write);
            if (!match.Matched()) {
                break;
            }
            ++written;
        }
        return written;
    };
    return backend;
}

std::unique_ptr<ListRoutes> routes;
const ComponentRegistration component({"inventory.lists",
    [](Channel& channel, const std::filesystem::path&) {
        routes = std::make_unique<ListRoutes>(channel, Engine(channel));
    },
    [] {
        routes.reset();
    }});

}
}
