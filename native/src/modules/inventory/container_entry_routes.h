#pragma once

#include "../forms/routes.h"
#include "../forms/service.h"
#include <cstdint>
#include <functional>
#include <vector>

namespace f4forge::inventory {

// One entry of a base form's default container contents. The item can be a
// leveled list, which the engine resolves when it fills an inventory.
struct ContainerEntry {
    std::uint32_t itemFormId = 0;
    std::int32_t count = 0;
};

using ContainerEntries = std::vector<ContainerEntry>;

// Engine read behind the container entry route. It receives an ID the route
// has already validated against the current session.
struct ContainerEntryBackend {
    // Entries of a container or actor base form; a reference reports its base object's entries.
    std::function<ContainerEntries(std::uint32_t formId)> entries;
};

// Route:
//   inventory.container_entries {formId, session} -> [{itemFormId, count}, ...]
class ContainerEntryRoutes final {
public:
    ContainerEntryRoutes(Channel& channel, forms::Session& session, ContainerEntryBackend backend);

private:
    forms::Session& session_;
    ContainerEntryBackend backend_;
    forms::RouteSet routes_;
};

}
