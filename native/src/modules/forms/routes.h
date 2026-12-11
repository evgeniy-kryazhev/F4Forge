#pragma once

#include "arguments.h"
#include "service.h"
#include <cstddef>
#include <cstdint>
#include <functional>
#include <string>
#include <vector>

// Engine-free building blocks shared by the forms query routes. They page long
// results and own channel registrations, so the routes can be tested without
// launching the game.
namespace f4forge::forms {

using FormIds = std::vector<std::uint32_t>;
using DescribeForm = std::function<DataValue(std::uint32_t)>;

// Builds {"items": [descriptions], "nextOffset": number or null}. Forms that no
// longer exist are skipped; every description carries the session generation.
DataValue DescribePage(const FormIds& ids, Page page, const DescribeForm& describe, std::uint64_t generation);

// Converts form IDs to a wire array.
DataValue FormIdList(const FormIds& ids);

// Owns a group of channel registrations and removes all of them together.
class RouteSet final {
public:
    explicit RouteSet(Channel& channel);
    ~RouteSet();
    RouteSet(const RouteSet&) = delete;
    RouteSet& operator=(const RouteSet&) = delete;

    void Add(std::string name, Channel::Handler handler);

private:
    Channel& channel_;
    std::vector<std::uint64_t> registrations_;
};

}
