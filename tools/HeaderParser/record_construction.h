#pragma once

#include <clang-c/Index.h>
#include <optional>
#include <set>
#include <string>

std::optional<std::string> ConstructorIssue(CXCursor constructor, CXCursor record, const std::set<std::string>& symbols);
