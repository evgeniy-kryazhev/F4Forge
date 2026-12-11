#include "keyword_routes.h"
#include <stdexcept>

namespace f4forge::forms {

KeywordRoutes::KeywordRoutes(Channel& channel, Session& session, KeywordBackend backend)
    : session_(session), backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.keywords || !backend_.hasKeyword) {
        throw std::invalid_argument("A complete keyword backend is required.");
    }
    routes_.Add("forms.keywords", [this](const DataValue& arguments) {
        session_.Require(RequiredSession(arguments, "session"));
        return FormIdList(backend_.keywords(RequiredFormId(arguments, "formId")));
    });
    routes_.Add("forms.has_keyword", [this](const DataValue& arguments) {
        session_.Require(RequiredSession(arguments, "session"));
        session_.Require(RequiredSession(arguments, "keywordSession"));
        return DataValue(backend_.hasKeyword(
            RequiredFormId(arguments, "formId"), RequiredFormId(arguments, "keywordFormId")));
    });
}

}
