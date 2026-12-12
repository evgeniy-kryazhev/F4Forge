#pragma once

#include "container_entry_routes.h"

namespace f4forge::inventory {

// Engine edits behind the container edit routes. Each receives a base form ID the
// route has already validated against the current session. The edits change the
// default contents in memory only; they are not saved and apply to inventories the
// engine builds afterwards, such as when a container resets.
struct ContainerEditBackend {
    // Adds the entry, or adds its count to an existing entry for the same item; returns the engine result.
    std::function<bool(std::uint32_t containerFormId, const ContainerEntry& entry)> add;
    std::function<void(std::uint32_t containerFormId, const ContainerEntries& entries)> addMany;
    // Removes every entry for the item; false when there was none.
    std::function<bool(std::uint32_t containerFormId, std::uint32_t itemFormId)> remove;
};

// Routes:
//   inventory.add_container_entry    {formId, session, itemFormId, count} -> bool
//   inventory.add_container_entries  {formId, session, entries: [{itemFormId, count}, ...]} -> true
//   inventory.remove_container_entry {formId, session, itemFormId} -> bool
class ContainerEditRoutes final {
public:
    ContainerEditRoutes(Channel& channel, forms::Session& session, ContainerEditBackend backend);

private:
    forms::Session& session_;
    ContainerEditBackend backend_;
    forms::RouteSet routes_;
};

inline constexpr std::size_t MaxContainerEntriesPerCall = 256;

// Reads a non-empty list of entries with distinct items and positive counts.
ContainerEntries ReadContainerEntries(const DataValue& arguments);

}
