#include "list_routes.h"
#include "item_health_routes.h"
#include "../forms/arguments.h"
#include <algorithm>
#include <stdexcept>

namespace f4forge::inventory {
namespace {

DataValue StackList(const InventoryStacks& stacks)
{
    auto list = DataValue::array();
    for (const auto& stack : stacks) {
        list.push_back(StackValue(stack));
    }
    return list;
}

// Removal of count items from a stack must stay within the stack and leave equipped items alone.
void RequireRemovable(const InventoryStack& stack, std::int32_t count)
{
    if (stack.state.equipped) {
        throw std::invalid_argument("The stack is equipped. Unequip it before removing items from the list.");
    }
    if (static_cast<std::uint32_t>(count) > stack.state.count) {
        throw std::invalid_argument("count exceeds the number of items in the stack.");
    }
}

}

ListRoutes::ListRoutes(Channel& channel, ListBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.entry || !backend_.stacks || !backend_.itemStacks || !backend_.add || !backend_.remove
        || !backend_.removeFromStack || !backend_.clear || !backend_.fill || !backend_.create || !backend_.destroy
        || !backend_.setAllHealth) {
        throw std::invalid_argument("A complete inventory list backend is required.");
    }
    routes_.Add("inventory.list_entry", [this](const DataValue& arguments) {
        forms::RequiredFormId(arguments, "itemFormId");
        const auto entry = backend_.entry(arguments);
        const DataValue index = entry.index ? DataValue(*entry.index) : DataValue(nullptr);
        return DataValue{{"index", index}, {"listCount", entry.listCount}, {"objectCount", entry.objectCount}};
    });
    routes_.Add("inventory.item_stacks", [this](const DataValue& arguments) {
        forms::RequiredFormId(arguments, "itemFormId");
        return StackList(backend_.itemStacks(arguments));
    });
    routes_.Add("inventory.list_add_item", [this](const DataValue& arguments) {
        forms::RequiredFormId(arguments, "itemFormId");
        backend_.add(arguments, ReadCount(arguments));
        return DataValue(true);
    });
    routes_.Add("inventory.list_remove_item", [this](const DataValue& arguments) {
        const auto itemFormId = forms::RequiredFormId(arguments, "itemFormId");
        const auto count = ReadCount(arguments);
        const auto stacks = backend_.stacks(arguments);
        const auto first = std::ranges::find_if(stacks, [itemFormId](const InventoryStack& stack) {
            return stack.itemFormId == itemFormId && stack.stackIndex == 0;
        });
        if (first == stacks.end()) {
            throw std::invalid_argument("The inventory does not hold the item.");
        }
        RequireRemovable(*first, count);
        backend_.remove(arguments, count);
        return DataValue(true);
    });
    routes_.Add("inventory.list_remove_stack", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        const auto count = ReadCount(arguments);
        RequireRemovable(FindStack(backend_.stacks(arguments), instance), count);
        backend_.removeFromStack(arguments, instance, count);
        return DataValue(true);
    });
    routes_.Add("inventory.list_clear", [this](const DataValue& arguments) {
        backend_.clear(arguments);
        return DataValue(true);
    });
    routes_.Add("inventory.list_fill", [this](const DataValue& arguments) {
        backend_.fill(arguments, forms::RequiredFormId(arguments, "sourceFormId"));
        return DataValue(true);
    });
    routes_.Add("inventory.list_create", [this](const DataValue& arguments) {
        return DataValue(backend_.create(arguments));
    });
    routes_.Add("inventory.list_destroy", [this](const DataValue& arguments) {
        return DataValue(backend_.destroy(arguments));
    });
    routes_.Add("inventory.set_all_item_health", [this](const DataValue& arguments) {
        forms::RequiredFormId(arguments, "itemFormId");
        return DataValue(backend_.setAllHealth(arguments, ReadHealth(arguments)));
    });
}

}
