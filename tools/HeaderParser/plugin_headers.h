#pragma once

#include <clang-c/Index.h>
#include <filesystem>
#include <string>
#include <vector>

struct PluginHeaders {
    std::string facade;
    std::string catalog;
    std::string events;
};

PluginHeaders DiscoverPlugins(CXIndex index, const std::filesystem::path& commonInclude,
    const std::vector<const char*>& clangFlags);
