#pragma once

#include "routes.h"

namespace f4forge::forms {

// Engine reads behind the object modification (OMOD) routes.
struct ObjectModBackend {
    // Copied OMOD fields; throws std::invalid_argument when the form is not an OMOD.
    std::function<DataValue(std::uint32_t objectModFormId)> describe;
    // OMODs that use the given item as their loose (inventory) mod.
    std::function<FormIds(std::uint32_t looseModFormId)> forLooseMod;
};

// Routes:
//   forms.object_mod                {formId, session} -> object mod description
//   forms.object_mods_for_loose_mod {formId, session} -> [objectModFormId, ...]
class ObjectModRoutes final {
public:
    ObjectModRoutes(Channel& channel, Session& session, ObjectModBackend backend);

private:
    Session& session_;
    ObjectModBackend backend_;
    RouteSet routes_;
};

}
