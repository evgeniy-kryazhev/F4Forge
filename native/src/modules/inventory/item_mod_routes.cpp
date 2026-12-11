#include "item_mod_routes.h"
#include <stdexcept>

namespace f4forge::inventory {

ItemModRoutes::ItemModRoutes(Channel& channel, ItemModBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.stacks || !backend_.modify || !backend_.attachFacts || !backend_.refreshEquipped) {
        throw std::invalid_argument("A complete item modification backend is required.");
    }
    routes_.Add("inventory.attach_item_mod", [this](const DataValue& arguments) { return Change(arguments, true); });
    routes_.Add("inventory.remove_item_mod", [this](const DataValue& arguments) { return Change(arguments, false); });
    routes_.Add("inventory.can_attach_item_mod", [this](const DataValue& arguments) {
        const auto instance = ReadItemInstance(arguments);
        const auto mod = ReadModRequest(arguments);
        const auto stacks = backend_.stacks(arguments);
        const auto check = CheckAttach(backend_.attachFacts(arguments, FindStack(stacks, instance), mod.modFormId));
        return DataValue{{"canAttach", check.canAttach}, {"reason", check.reason}};
    });
}

DataValue ItemModRoutes::Change(const DataValue& arguments, bool attach)
{
    const auto instance = ReadItemInstance(arguments);
    const auto mod = ReadModRequest(arguments);
    if (arguments.contains("rank") && !arguments.at("rank").is_null()) {
        throw std::invalid_argument("rank is not supported when changing an existing item.");
    }
    const auto before = FindStack(backend_.stacks(arguments), instance).state;
    if (!attach && !HasMod(before, mod.modFormId)) {
        throw std::invalid_argument("The modification is not attached to the item.");
    }

    const bool success = backend_.modify(arguments, instance, mod, attach);

    const auto matches = [&](const StackState& state) {
        return attach ? HasMod(state, mod.modFormId) : HasModsAfterRemove(state, before, mod.modFormId);
    };
    auto after = backend_.stacks(arguments);
    const auto* changed = LocateChangedStack(after, instance.itemFormId, instance.stackIndex, matches);
    if (success && changed != nullptr && before.equipped) {
        backend_.refreshEquipped(arguments, *changed);
        // Re-equipping can move the stack again; report where it ended up.
        after = backend_.stacks(arguments);
        changed = LocateChangedStack(after, instance.itemFormId, instance.stackIndex, matches);
    }
    return ChangeResult(success, changed);
}

}
