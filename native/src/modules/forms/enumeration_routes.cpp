#include "enumeration_routes.h"
#include <stdexcept>

namespace f4forge::forms {

std::string ReadFormType(const DataValue& arguments)
{
    const auto invalid = std::invalid_argument("type must be a four-character record type, such as WEAP.");
    if (!arguments.is_object() || !arguments.contains("type") || !arguments.at("type").is_string()) {
        throw invalid;
    }
    const auto type = arguments.at("type").get<std::string>();
    if (type.size() != 4) {
        throw invalid;
    }
    for (const auto character : type) {
        const bool valid = (character >= 'A' && character <= 'Z') || (character >= '0' && character <= '9')
            || character == '_';
        if (!valid) {
            throw invalid;
        }
    }
    return type;
}

EnumerationRoutes::EnumerationRoutes(Channel& channel, Session& session, EnumerationBackend backend)
    : session_(session), backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.byType || !backend_.listEntries || !backend_.listContains || !backend_.describe) {
        throw std::invalid_argument("A complete form enumeration backend is required.");
    }
    routes_.Add("forms.by_type", [this](const DataValue& arguments) {
        const auto type = ReadFormType(arguments);
        const auto page = ReadPage(arguments);
        const auto generation = session_.Require();
        return DescribePage(backend_.byType(type), page, backend_.describe, generation);
    });
    routes_.Add("forms.list", [this](const DataValue& arguments) {
        const auto generation = session_.Require(RequiredSession(arguments, "session"));
        const auto page = ReadPage(arguments);
        return DescribePage(backend_.listEntries(RequiredFormId(arguments, "formId")), page,
            backend_.describe, generation);
    });
    routes_.Add("forms.list_contains", [this](const DataValue& arguments) {
        session_.Require(RequiredSession(arguments, "session"));
        session_.Require(RequiredSession(arguments, "itemSession"));
        return DataValue(backend_.listContains(
            RequiredFormId(arguments, "formId"), RequiredFormId(arguments, "itemFormId")));
    });
}

}
