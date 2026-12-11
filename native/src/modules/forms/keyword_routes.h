#pragma once

#include "routes.h"

namespace f4forge::forms {

// Engine reads behind the keyword routes. Both receive IDs the route has already
// validated against the current session.
struct KeywordBackend {
    // Keyword form IDs attached to a form; references report their base object's keywords.
    std::function<FormIds(std::uint32_t formId)> keywords;
    std::function<bool(std::uint32_t formId, std::uint32_t keywordFormId)> hasKeyword;
};

// Routes:
//   forms.keywords    {formId, session} -> [keywordFormId, ...]
//   forms.has_keyword {formId, session, keywordFormId, keywordSession} -> bool
class KeywordRoutes final {
public:
    KeywordRoutes(Channel& channel, Session& session, KeywordBackend backend);

private:
    Session& session_;
    KeywordBackend backend_;
    RouteSet routes_;
};

}
