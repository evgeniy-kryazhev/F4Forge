#pragma once

#include "../forms/routes.h"
#include "../forms/service.h"
#include <cstdint>
#include <functional>

namespace f4forge::inventory {

// Engine read behind the armor slot route. It receives IDs the route has already
// validated against the current session.
struct ArmorSlotBackend {
    // Whether two armor forms occupy at least one common body slot.
    std::function<bool(std::uint32_t armorFormId, std::uint32_t otherArmorFormId)> overlap;
};

// Route:
//   inventory.armor_slots_overlap {formId, otherFormId, session} -> bool
class ArmorSlotRoutes final {
public:
    ArmorSlotRoutes(Channel& channel, forms::Session& session, ArmorSlotBackend backend);

private:
    forms::Session& session_;
    ArmorSlotBackend backend_;
    forms::RouteSet routes_;
};

}
