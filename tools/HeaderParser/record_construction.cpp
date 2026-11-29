#include "record_construction.h"
#include "clang_helpers.h"

#include <algorithm>
#include <map>

namespace {

bool HasNoVtableAttribute(CXCursor record)
{
    const auto unit = clang_Cursor_getTranslationUnit(record);
    for (const auto attribute : Children(record)) {
        if (!clang_isAttribute(clang_getCursorKind(attribute))) {
            continue;
        }
        CXToken* tokens = nullptr;
        unsigned count = 0;
        clang_tokenize(unit, clang_getCursorExtent(attribute), &tokens, &count);
        bool noVtable = false;
        for (unsigned index = 0; index < count; ++index) {
            if (Text(clang_getTokenSpelling(unit, tokens[index])) == "novtable") {
                noVtable = true;
                break;
            }
        }
        clang_disposeTokens(unit, tokens, count);
        if (noVtable) {
            return true;
        }
    }
    return false;
}

void CollectVirtualMethods(CXCursor record, std::map<std::string, CXCursor>& methods)
{
    const auto members = Children(record);
    for (const auto member : members) {
        if (clang_getCursorKind(member) == CXCursor_CXXBaseSpecifier) {
            const auto base = clang_getTypeDeclaration(clang_getCursorType(member));
            CollectVirtualMethods(clang_getCursorDefinition(base), methods);
        }
    }
    for (const auto member : members) {
        if (!clang_CXXMethod_isVirtual(member)) {
            continue;
        }
        CXCursor* overridden = nullptr;
        unsigned count = 0;
        clang_getOverriddenCursors(member, &overridden, &count);
        for (unsigned index = 0; index < count; ++index) {
            methods.erase(Text(clang_getCursorUSR(overridden[index])));
        }
        clang_disposeOverriddenCursors(overridden);
        methods[Text(clang_getCursorUSR(member))] = member;
    }
}

bool CallsEngineConstructor(CXCursor node, CXCursor record, std::set<std::string>& visited)
{
    for (const auto child : Children(node)) {
        if (clang_getCursorKind(child) == CXCursor_CallExpr) {
            const auto target = clang_getCursorReferenced(child);
            const auto name = Text(clang_getCursorSpelling(target));
            if (name == "EMPLACE_VTABLE" || (name == "ctor" && clang_equalCursors(clang_getCursorSemanticParent(target), record))) {
                return true;
            }
            if (clang_getCursorKind(target) == CXCursor_Constructor &&
                clang_equalCursors(clang_getCursorSemanticParent(target), record) && visited.insert(Text(clang_getCursorUSR(target))).second &&
                CallsEngineConstructor(clang_getCursorDefinition(target), record, visited)) {
                return true;
            }
        }
        if (CallsEngineConstructor(child, record, visited)) {
            return true;
        }
    }
    return false;
}

}

std::optional<std::string> ConstructorIssue(CXCursor constructor, CXCursor record, const std::set<std::string>& symbols)
{
    if (clang_CXXRecord_isAbstract(record)) {
        return "abstract class cannot be constructed";
    }
    for (const auto member : Children(record)) {
        if (clang_getCursorKind(member) != CXCursor_Destructor) {
            continue;
        }
        if (clang_getCXXAccessSpecifier(member) != CX_CXXPublic || clang_CXXMethod_isDeleted(member)) {
            return "owned instance has no accessible destructor";
        }
        if (!clang_CXXMethod_isDefaulted(member) && clang_Cursor_isNull(clang_getCursorDefinition(member)) &&
            !symbols.contains(Text(clang_Cursor_getMangling(member)))) {
            return "owned instance has no linked destructor";
        }
    }
    std::map<std::string, CXCursor> virtuals;
    CollectVirtualMethods(record, virtuals);
    if (virtuals.empty()) {
        return std::nullopt;
    }
    const auto decorated = Text(clang_Cursor_getMangling(constructor));
    if (!clang_Cursor_isFunctionInlined(constructor) && symbols.contains(decorated)) {
        return std::nullopt;
    }
    if (!HasNoVtableAttribute(record)) {
        const auto end = decorated.find("@@");
        if (decorated.starts_with("??0") && end != std::string::npos) {
            const auto prefix = "??_7" + decorated.substr(3, end - 1);
            const auto found = symbols.lower_bound(prefix);
            if (found != symbols.end() && found->starts_with(prefix)) {
                return std::nullopt;
            }
        }
        const bool localVtable = std::ranges::all_of(virtuals, [&](const auto& entry) {
            const auto member = entry.second;
            return clang_CXXMethod_isDefaulted(member) || !clang_Cursor_isNull(clang_getCursorDefinition(member)) ||
                symbols.contains(Text(clang_Cursor_getMangling(member)));
        });
        if (localVtable) {
            return std::nullopt;
        }
    }
    std::set<std::string> visited;
    if (CallsEngineConstructor(clang_getCursorDefinition(constructor), record, visited)) {
        return std::nullopt;
    }
    return "constructor lacks a linkable vtable or an engine vtable initializer";
}
