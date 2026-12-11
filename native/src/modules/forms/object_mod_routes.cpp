#include "object_mod_routes.h"
#include <stdexcept>

namespace f4forge::forms {

ObjectModRoutes::ObjectModRoutes(Channel& channel, Session& session, ObjectModBackend backend)
    : session_(session), backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.describe || !backend_.forLooseMod) {
        throw std::invalid_argument("A complete object mod backend is required.");
    }
    routes_.Add("forms.object_mod", [this](const DataValue& arguments) {
        session_.Require(RequiredSession(arguments, "session"));
        return backend_.describe(RequiredFormId(arguments, "formId"));
    });
    routes_.Add("forms.object_mods_for_loose_mod", [this](const DataValue& arguments) {
        session_.Require(RequiredSession(arguments, "session"));
        return FormIdList(backend_.forLooseMod(RequiredFormId(arguments, "formId")));
    });
}

}
