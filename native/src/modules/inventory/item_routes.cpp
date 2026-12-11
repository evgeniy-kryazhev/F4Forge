#include "item_routes.h"
#include <algorithm>
#include <stdexcept>

namespace f4forge::inventory {

const InventoryStack& FindStack(const InventoryStacks& stacks, const ItemInstance& instance)
{
    for (const auto& stack : stacks) {
        if (stack.itemFormId == instance.itemFormId && stack.stackIndex == instance.stackIndex
            && Fingerprint(stack.state) == instance.fingerprint) {
            return stack;
        }
    }
    throw std::runtime_error("The inventory item changed. Read the inventory again.");
}

DataValue StackValue(const InventoryStack& stack)
{
    auto value = StackStateValue(stack.state);
    value["itemFormId"] = stack.itemFormId;
    value["stackIndex"] = stack.stackIndex;
    if (stack.details) {
        value.update(stack.details());
    }
    return value;
}

ItemInstanceRoutes::ItemInstanceRoutes(Channel& channel, ItemInstanceBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.stacks || !backend_.remove || !backend_.rename) {
        throw std::invalid_argument("A complete inventory item backend is required.");
    }
    routes_.Add("inventory.items", [this](const DataValue& arguments) {
        const auto page = forms::ReadPage(arguments);
        const auto stacks = backend_.stacks(arguments);
        auto items = DataValue::array();
        const auto end = page.offset < stacks.size() ? std::min(stacks.size(), page.offset + page.limit) : stacks.size();
        for (auto index = page.offset; index < end; ++index) {
            items.push_back(StackValue(stacks[index]));
        }
        const DataValue next = end < stacks.size() ? DataValue(end) : DataValue(nullptr);
        return DataValue{{"items", std::move(items)}, {"nextOffset", next}};
    });
    routes_.Add("inventory.item", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        return StackValue(FindStack(backend_.stacks(arguments), instance));
    });
    routes_.Add("inventory.remove_item", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        const auto count = ReadCount(arguments);
        const auto& stack = FindStack(backend_.stacks(arguments), instance);
        if (static_cast<std::uint32_t>(count) > stack.state.count) {
            throw std::invalid_argument("count exceeds the number of items in the stack.");
        }
        backend_.remove(arguments, instance, count);
        return DataValue(true);
    });
    routes_.Add("inventory.set_item_name", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        const auto name = ReadDisplayName(arguments);
        FindStack(backend_.stacks(arguments), instance);
        backend_.rename(arguments, instance, name);
        return DataValue(true);
    });
}

}
