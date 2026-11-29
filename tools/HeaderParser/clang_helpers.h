#pragma once

#include <clang-c/Index.h>
#include <initializer_list>
#include <string>
#include <string_view>
#include <vector>

inline std::string Text(CXString value)
{
    const auto* text = clang_getCString(value);
    std::string result = text ? text : "";
    clang_disposeString(value);
    return result;
}

inline std::vector<CXCursor> Children(CXCursor parent)
{
    std::vector<CXCursor> children;
    clang_visitChildren(parent, [](CXCursor child, CXCursor, CXClientData data) {
        static_cast<std::vector<CXCursor>*>(data)->push_back(child);
        return CXChildVisit_Continue;
    }, &children);
    return children;
}

inline bool BeginsWithTokens(CXCursor cursor, std::initializer_list<std::string_view> prefix)
{
    const auto unit = clang_Cursor_getTranslationUnit(cursor);
    CXToken* tokens = nullptr;
    unsigned count = 0;
    clang_tokenize(unit, clang_getCursorExtent(cursor), &tokens, &count);
    bool matches = count >= prefix.size();
    unsigned index = 0;
    for (const auto spelling : prefix) {
        if (!matches || Text(clang_getTokenSpelling(unit, tokens[index])) != spelling) {
            matches = false;
            break;
        }
        ++index;
    }
    clang_disposeTokens(unit, tokens, count);
    return matches;
}
