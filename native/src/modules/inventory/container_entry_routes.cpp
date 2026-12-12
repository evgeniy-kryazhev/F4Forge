#include "container_entry_routes.h"
#include "../forms/arguments.h"
#include <stdexcept>

namespace f4forge::inventory {

ContainerEntryRoutes::ContainerEntryRoutes(Channel& channel, forms::Session& session, ContainerEntryBackend backend)
    : session_(session), backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.entries) {
        throw std::invalid_argument("A complete container entry backend is required.");
    }
    routes_.Add("inventory.container_entries", [this](const DataValue& arguments) {
        session_.Require(forms::RequiredSession(arguments, "session"));
        auto entries = DataValue::array();
        for (const auto& entry : backend_.entries(forms::RequiredFormId(arguments, "formId"))) {
            entries.push_back({{"itemFormId", entry.itemFormId}, {"count", entry.count}});
        }
        return entries;
    });
}

}
