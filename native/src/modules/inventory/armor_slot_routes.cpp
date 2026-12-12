#include "armor_slot_routes.h"
#include <stdexcept>

namespace f4forge::inventory {

ArmorSlotRoutes::ArmorSlotRoutes(Channel& channel, forms::Session& session, ArmorSlotBackend backend)
    : session_(session), backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.overlap) {
        throw std::invalid_argument("A complete armor slot backend is required.");
    }
    routes_.Add("inventory.armor_slots_overlap", [this](const DataValue& arguments) {
        const auto armor = forms::RequiredFormId(arguments, "formId");
        const auto other = forms::RequiredFormId(arguments, "otherFormId");
        session_.Require(forms::RequiredSession(arguments, "session"));
        return DataValue(backend_.overlap(armor, other));
    });
}

}
