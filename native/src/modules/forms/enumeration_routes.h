#pragma once

#include "routes.h"

namespace f4forge::forms {

// Engine reads behind the form enumeration routes.
struct EnumerationBackend {
    // Loaded forms of one record type, such as "WEAP"; throws for an unknown type.
    std::function<FormIds(const std::string& type)> byType;
    // Entries of a form list (FLST), including entries added by scripts.
    std::function<FormIds(std::uint32_t formListId)> listEntries;
    std::function<bool(std::uint32_t formListId, std::uint32_t formId)> listContains;
    // Same description shape as forms.describe, or null for a missing form.
    DescribeForm describe;
};

// Routes (paged results are {items: [description], nextOffset: number or null}):
//   forms.by_type       {type, offset?, limit?} -> page
//   forms.list          {formId, session, offset?, limit?} -> page
//   forms.list_contains {formId, session, itemFormId, itemSession} -> bool
class EnumerationRoutes final {
public:
    EnumerationRoutes(Channel& channel, Session& session, EnumerationBackend backend);

private:
    Session& session_;
    EnumerationBackend backend_;
    RouteSet routes_;
};

// Record types are four characters made of capital letters, digits, or '_'.
std::string ReadFormType(const DataValue& arguments);

}
