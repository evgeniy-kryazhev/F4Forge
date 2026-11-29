#pragma once

#include <clang-c/Index.h>
#include <optional>
#include <string>

struct Type {
    std::string native;
    std::string managed;
};

bool Identifier(const std::string& name);
bool GameRecord(CXCursor record);
std::optional<Type> LegacyType(CXType original, bool result);
std::string NativeTypeName(CXType type, CXCursor context);
std::optional<Type> MapType(CXType original, bool result, CXCursor context);
std::string WrapperName(const std::string& name);
