#include "container_edit_routes.h"
#include "item_instance.h"
#include "../forms/arguments.h"
#include <algorithm>
#include <stdexcept>
#include <string>

namespace f4forge::inventory {

ContainerEntries ReadContainerEntries(const DataValue& arguments)
{
    if (!arguments.is_object() || !arguments.contains("entries") || !arguments.at("entries").is_array()) {
        throw std::invalid_argument("entries must be an array.");
    }
    const auto& list = arguments.at("entries");
    if (list.empty() || list.size() > MaxContainerEntriesPerCall) {
        throw std::invalid_argument("entries must hold 1 to " + std::to_string(MaxContainerEntriesPerCall) + " items.");
    }
    ContainerEntries entries;
    for (const auto& value : list) {
        const ContainerEntry entry{forms::RequiredFormId(value, "itemFormId"), ReadCount(value)};
        if (std::ranges::any_of(entries, [&entry](const ContainerEntry& other) { return other.itemFormId == entry.itemFormId; })) {
            throw std::invalid_argument("entries must name each item once.");
        }
        entries.push_back(entry);
    }
    return entries;
}

ContainerEditRoutes::ContainerEditRoutes(Channel& channel, forms::Session& session, ContainerEditBackend backend)
    : session_(session), backend_(std::move(backend)), routes_(channel)
{
    if (!backend_.add || !backend_.addMany || !backend_.remove) {
        throw std::invalid_argument("A complete container edit backend is required.");
    }
    routes_.Add("inventory.add_container_entry", [this](const DataValue& arguments) {
        const ContainerEntry entry{forms::RequiredFormId(arguments, "itemFormId"), ReadCount(arguments)};
        session_.Require(forms::RequiredSession(arguments, "session"));
        return DataValue(backend_.add(forms::RequiredFormId(arguments, "formId"), entry));
    });
    routes_.Add("inventory.add_container_entries", [this](const DataValue& arguments) {
        const auto entries = ReadContainerEntries(arguments);
        session_.Require(forms::RequiredSession(arguments, "session"));
        backend_.addMany(forms::RequiredFormId(arguments, "formId"), entries);
        return DataValue(true);
    });
    routes_.Add("inventory.remove_container_entry", [this](const DataValue& arguments) {
        const auto itemFormId = forms::RequiredFormId(arguments, "itemFormId");
        session_.Require(forms::RequiredSession(arguments, "session"));
        return DataValue(backend_.remove(forms::RequiredFormId(arguments, "formId"), itemFormId));
    });
}

}
