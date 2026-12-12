#include "handle_routes.h"
#include <limits>
#include <stdexcept>

namespace f4forge::inventory {

std::uint32_t ReadHandle(const DataValue& arguments)
{
    if (!arguments.is_object() || !arguments.contains("handle")) {
        throw std::invalid_argument("handle is required.");
    }
    return static_cast<std::uint32_t>(
        forms::ReadUnsigned(arguments.at("handle"), "handle", std::numeric_limits<std::uint32_t>::max()));
}

HandleRoutes::HandleRoutes(Channel& channel, HandleBackend backend)
    : backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.find || !backend_.item || !backend_.merge) {
        throw std::invalid_argument("A complete inventory handle backend is required.");
    }
    routes_.Add("inventory.find_handle", [this](const DataValue& arguments) {
        forms::RequiredFormId(arguments, "itemFormId");
        const auto handle = backend_.find(arguments);
        return handle ? DataValue(*handle) : DataValue(nullptr);
    });
    routes_.Add("inventory.handle_item", [this](const DataValue& arguments) {
        const auto item = backend_.item(ReadHandle(arguments));
        if (!item) {
            return DataValue(nullptr);
        }
        return DataValue{{"ownerFormId", item->ownerFormId}, {"itemFormId", item->itemFormId}, {"count", item->count},
            {"stackCount", item->stackCount}};
    });
    routes_.Add("inventory.merge_handle_stacks", [this](const DataValue& arguments) {
        return DataValue(backend_.merge(ReadHandle(arguments)));
    });
}

}
