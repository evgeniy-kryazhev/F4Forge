#include "clang_helpers.h"
#include "data_catalog.h"
#include "event_catalog.h"
#include "managed_name.h"
#include "library_symbols.h"
#include "binding_types.h"
#include "record_construction.h"
#include "plugin_headers.h"

#include <algorithm>
#include <cstdint>
#include <filesystem>
#include <fstream>
#include <iostream>
#include <map>
#include <memory>
#include <optional>
#include <set>
#include <sstream>
#include <stdexcept>
#include <string>
#include <string_view>
#include <vector>

namespace fs = std::filesystem;

namespace {

struct Parameter {
    Type type;
    std::string name;
};

struct Method {
    std::string owner;
    std::string name;
    bool constructor;
    bool conversion;
    bool variadic;
    bool legacy;
    bool isStatic;
    bool isConst;
    bool deprecated;
    Type result;
    std::string qualifier;
    std::vector<Parameter> parameters;

    std::string ManagedName() const
    {
        if (constructor) {
            return "Create";
        }
        if (conversion) {
            return "Convert";
        }
        return WrapperName(name);
    }

    std::string ParameterTypes() const
    {
        std::string types;
        for (const auto& parameter : parameters) {
            if (!types.empty()) {
                types += ", ";
            }
            types += parameter.type.native;
        }
        if (variadic) {
            types += types.empty() ? "..." : ", ...";
        }
        return types;
    }

    std::string Route() const
    {
        return owner + "::" + name + "(" + ParameterTypes() + ")" + qualifier;
    }
};

void CheckDiagnostics(CXTranslationUnit unit)
{
    for (unsigned i = 0; i < clang_getNumDiagnostics(unit); ++i) {
        const auto diagnostic = clang_getDiagnostic(unit, i);
        const auto severity = clang_getDiagnosticSeverity(diagnostic);
        const auto message = Text(clang_formatDiagnostic(diagnostic, clang_defaultDiagnosticDisplayOptions()));
        clang_disposeDiagnostic(diagnostic);
        if (severity >= CXDiagnostic_Error) {
            throw std::runtime_error(message);
        }
    }
}

struct Catalog {
    std::set<std::string> symbols;
    std::map<std::string, std::set<std::string>> templateLookups;
    std::map<std::string, std::set<std::string>> templateData;
    EventCatalog events;
    DataCatalog data;
    std::size_t headerCount = 0;
    std::map<std::string, Method> methods;
    std::vector<std::string> skipped;
    std::set<std::string> languageDeclarations;

    void RecordUnavailableScope(CXCursor scope, const std::string& path, const std::string& reason)
    {
        skipped.push_back(path + " — " + reason);
        for (const auto child : Children(scope)) {
            const auto kind = clang_getCursorKind(child);
            if (!clang_isDeclaration(kind) || kind == CXCursor_ParmDecl || kind == CXCursor_CXXAccessSpecifier ||
                kind == CXCursor_TemplateTypeParameter || kind == CXCursor_NonTypeTemplateParameter ||
                kind == CXCursor_TemplateTemplateParameter) {
                continue;
            }
            const auto name = Text(clang_getCursorDisplayName(child));
            if (!name.empty()) {
                RecordUnavailableScope(child, path + "::" + name, reason);
            }
        }
    }

    void ReadMethod(CXCursor cursor, const std::string& owner, bool isFree = false)
    {
        const auto kind = clang_getCursorKind(cursor);
        const bool constructor = kind == CXCursor_Constructor;
        const bool conversion = kind == CXCursor_ConversionFunction;
        const auto record = clang_getCursorSemanticParent(cursor);
        auto name = Text(clang_getCursorSpelling(cursor));
        const auto skip = [&](std::string reason) {
            skipped.push_back(owner + "::" + Text(clang_getCursorDisplayName(cursor)) + " — " + reason);
        };
        if (!isFree && clang_getCXXAccessSpecifier(cursor) != CX_CXXPublic) {
            skip(clang_getCXXAccessSpecifier(cursor) == CX_CXXPrivate ? "private member; external calls are inaccessible" : "protected member; external calls require derived-class access");
            return;
        }
        if (clang_CXXMethod_isDeleted(cursor)) {
            skip("explicitly deleted C++ function");
            return;
        }
        const auto availability = clang_getCursorAvailability(cursor);
        if (availability != CXAvailability_Available && availability != CXAvailability_Deprecated) {
            skip("Clang marks the declaration unavailable or inaccessible on the configured target");
            return;
        }
        if (!conversion && !Identifier(WrapperName(name))) {
            skip("no named C++ entry point");
            return;
        }
        if (constructor) {
            if (const auto issue = ConstructorIssue(cursor, record, symbols)) {
                skip(*issue);
                return;
            }
        }
        const bool headerImplementation = clang_CXXMethod_isVirtual(cursor) || clang_CXXMethod_isDefaulted(cursor) ||
            (clang_Cursor_isFunctionInlined(cursor) && !clang_Cursor_isNull(clang_getCursorDefinition(cursor)));
        if (!headerImplementation && !symbols.contains(Text(clang_Cursor_getMangling(cursor)))) {
            skip("no definition in the linked CommonLibF4 archive");
            return;
        }
        const auto nativeResult = clang_getCanonicalType(constructor ? clang_getCursorType(record) : clang_getCursorResultType(cursor));
        auto result = MapType(nativeResult, true, cursor);
        if (!result) {
            const auto type = Text(clang_getTypeSpelling(nativeResult));
            if (nativeResult.kind == CXType_Record && clang_CXXRecord_isAbstract(clang_getTypeDeclaration(nativeResult))) {
                skip("cannot return an abstract class by value: " + type);
            } else if (nativeResult.kind == CXType_Record && clang_Type_getSizeOf(nativeResult) < 0) {
                skip("cannot allocate by-value result without a complete record layout: " + type);
            } else {
                skip("result has no bridge wire representation: " + type);
            }
            return;
        }
        if (clang_isConstQualifiedType(nativeResult) && LegacyType(nativeResult, true)) {
            result->native += " const";
        }
        std::string qualifier;
        const bool isConst = clang_CXXMethod_isConst(cursor) != 0;
        if (isConst) {
            qualifier = " const";
        }
        const auto functionType = clang_getCursorType(cursor);
        const auto spelling = Text(clang_getTypeSpelling(functionType));
        if (spelling.substr(spelling.rfind(')') + 1).find("volatile") != std::string::npos) {
            qualifier += " volatile";
        }
        const auto refQualifier = clang_Type_getCXXRefQualifier(functionType);
        if (refQualifier == CXRefQualifier_LValue) {
            qualifier += " &";
        } else if (refQualifier == CXRefQualifier_RValue) {
            qualifier += " &&";
        }
        const bool legacy = !constructor && !conversion && !isFree && refQualifier == CXRefQualifier_None && GameRecord(clang_getCursorSemanticParent(cursor)) && Identifier(name)
            && headerImplementation && LegacyType(nativeResult, true).has_value();
        if (conversion) {
            name = "operator " + result->native;
        }
        const bool variadic = clang_Cursor_isVariadic(cursor) != 0;
        Method method{owner, name, constructor, conversion, variadic, legacy && !variadic, constructor || isFree || clang_CXXMethod_isStatic(cursor) != 0,
            isConst, availability == CXAvailability_Deprecated, *result, qualifier, {}};
        std::set<std::string> usedNames{"self"};
        for (int index = 0; index < clang_Cursor_getNumArguments(cursor); ++index) {
            const auto argument = clang_Cursor_getArgument(cursor, index);
            const auto parameter = MapType(clang_getCursorType(argument), false, cursor);
            if (!parameter) {
                skip("unsupported argument: " + Text(clang_getTypeSpelling(clang_getCursorType(argument))));
                return;
            }
            method.legacy = method.legacy && LegacyType(clang_getCursorType(argument), false).has_value();
            auto argumentName = Text(clang_getCursorSpelling(argument));
            if (argumentName.starts_with("a_") && Identifier(argumentName.substr(2))) {
                argumentName.erase(0, 2);
            }
            argumentName = ManagedIdentifier(argumentName, false);
            if (!Identifier(argumentName)) {
                argumentName = "arg" + std::to_string(index);
            }
            const auto baseName = argumentName;
            int suffix = 2;
            while (!usedNames.insert(argumentName).second) {
                argumentName = baseName + std::to_string(suffix++);
            }
            method.parameters.push_back({*parameter, "@" + argumentName});
        }
        const auto key = method.Route();
        // Lookup scopes can rediscover a declaration already visited through its definition.
        methods.try_emplace(key, std::move(method));
    }

    void ReadScope(CXCursor scope, const std::string& owner, const fs::path& includeRoot)
    {
        for (const auto member : Children(scope)) {
            CXFile file{};
            unsigned line = 0;
            clang_getSpellingLocation(clang_getCursorLocation(member), &file, &line, nullptr, nullptr);
            if (!file) {
                continue;
            }
            const auto relative = fs::absolute(Text(clang_getFileName(file))).lexically_normal().lexically_relative(includeRoot);
            if (relative.empty() || *relative.begin() == "..") {
                continue;
            }
            const auto kind = clang_getCursorKind(member);
            if (kind == CXCursor_CXXMethod || kind == CXCursor_FunctionDecl || kind == CXCursor_Constructor || kind == CXCursor_ConversionFunction) {
                // Out-of-class definitions are already represented by the declaring member.
                if (clang_equalCursors(clang_getCursorSemanticParent(member), scope)) {
                    ReadMethod(member, owner, kind == CXCursor_FunctionDecl);
                }
                continue;
            }
            const auto name = Text(clang_getCursorSpelling(member));
            const auto path = owner.empty() ? name : owner + "::" + name;
            const auto location = relative.generic_string() + ":" + std::to_string(line);
            if (kind == CXCursor_MacroDefinition) {
                languageDeclarations.insert(name + " (" + location + ") — preprocessor substitution; expansions are scanned at their declaration sites");
                continue;
            }
            if (kind == CXCursor_CXXBaseSpecifier || kind == CXCursor_FieldDecl || kind == CXCursor_EnumDecl || kind == CXCursor_VarDecl) {
                if (kind == CXCursor_CXXBaseSpecifier || clang_equalCursors(clang_getCursorSemanticParent(member), scope)) {
                    data.Read(member, owner, name, symbols, skipped);
                }
                if (kind == CXCursor_FieldDecl && Identifier(name) && clang_getCXXAccessSpecifier(member) == CX_CXXPublic) {
                    const auto record = clang_getTypeDeclaration(clang_getCanonicalType(clang_getCursorType(member)));
                    if (clang_Cursor_isAnonymous(record) && clang_equalCursors(clang_getCursorSemanticParent(record), scope)) {
                        const auto fieldType = "decltype(" + path + ")";
                        data.ReadLayout(record, fieldType);
                        ReadScope(record, fieldType, includeRoot);
                    }
                }
                continue;
            }
            if (kind == CXCursor_Destructor) {
                skipped.push_back(path + " — destruction requires ownership; owned values use NativeValue.Dispose(), borrowed game objects cannot be destroyed through the bridge");
                continue;
            }
            if (kind == CXCursor_FunctionTemplate || kind == CXCursor_ClassTemplate ||
                kind == CXCursor_ClassTemplatePartialSpecialization) {
                const auto display = Text(clang_getCursorDisplayName(member));
                RecordUnavailableScope(member, owner + "::" + display, "template requires concrete template arguments");
                continue;
            }
            if (kind != CXCursor_Namespace && kind != CXCursor_ClassDecl && kind != CXCursor_StructDecl && kind != CXCursor_UnionDecl) {
                if (clang_isDeclaration(kind) && kind != CXCursor_CXXAccessSpecifier) {
                    const auto category = Text(clang_getCursorKindSpelling(kind));
                    std::string reason;
                    if (kind == CXCursor_TypedefDecl || kind == CXCursor_TypeAliasDecl || kind == CXCursor_TypeAliasTemplateDecl) {
                        reason = "type alias; the target type determines the ABI";
                    } else if (kind == CXCursor_UsingDeclaration || kind == CXCursor_UsingDirective || kind == CXCursor_NamespaceAlias) {
                        reason = "C++ name lookup declaration; the target retains its original binding";
                    } else if (kind == CXCursor_StaticAssert || kind == CXCursor_ConceptDecl) {
                        reason = "compile-time constraint; no runtime entry point";
                    } else if (kind == CXCursor_FriendDecl) {
                        reason = "friend declaration grants C++ access; it does not grant the external bridge that access";
                    } else if (kind == CXCursor_UnexposedDecl && name.empty() && Children(member).empty()) {
                        reason = "empty declaration; no callable or storage";
                    } else if (kind == CXCursor_UnexposedDecl && !name.empty()) {
                        if (BeginsWithTokens(member, {"template"})) {
                            skipped.push_back(path + " (" + location + ") — variable template requires concrete template arguments");
                            continue;
                        }
                        skipped.push_back(path + " (" + location + ") — libclang provides neither a variable type nor a callable signature for this declaration");
                        continue;
                    } else {
                        skipped.push_back(path + " (" + location + ") — libclang " + category + " has no standalone binding rule");
                        continue;
                    }
                    languageDeclarations.insert(path + " (" + location + ") — " + reason);
                }
                continue;
            }
            const auto access = clang_getCXXAccessSpecifier(member);
            if (clang_Cursor_isAnonymousRecordDecl(member) && access != CX_CXXPrivate && access != CX_CXXProtected) {
                ReadScope(member, owner, includeRoot);
                continue;
            }
            if (clang_Cursor_isAnonymous(member) && access == CX_CXXPublic) {
                // Unnamed field types are visited via decltype(Owner::field).
                continue;
            }
            if (!Identifier(name) || access == CX_CXXPrivate || access == CX_CXXProtected) {
                RecordUnavailableScope(member, path, access == CX_CXXPrivate ? "private enclosing type" : access == CX_CXXProtected ? "protected enclosing type" : "scope has no name usable in a C++ binding expression");
                continue;
            }
            const auto primary = clang_getSpecializedCursorTemplate(member);
            if (clang_Cursor_isNull(primary)) {
                if (clang_isCursorDefinition(member)) {
                    if (kind != CXCursor_Namespace) {
                        data.ReadLayout(member, path);
                    }
                    ReadScope(member, path, includeRoot);
                } else if (clang_Cursor_isNull(clang_getCursorDefinition(member))) {
                    skipped.push_back(path + " — forward declaration only; pointers can cross the bridge, but the layout and members are unavailable");
                }
                continue;
            }
            const auto concrete = NativeTypeName(clang_getCanonicalType(clang_getCursorType(member)), member);
            if (clang_Type_getSizeOf(clang_getCursorType(member)) < 0) {
                skipped.push_back(concrete + " — specialization has no complete target layout");
                continue;
            }
            ReadScope(member, concrete, includeRoot);
            data.ReadLayout(member, concrete);
            // A full specialization supplies its own declarations, including empty
            // records and traits containing only aliases. It does not inherit the primary API.
            if (BeginsWithTokens(member, {"template", "<", ">"})) {
                continue;
            }
            // Extern template declarations have no lexical method children in libclang.
            // A using-declaration in a derived lookup scope resolves the complete overload
            // set with the actual template arguments substituted by the C++ compiler.
            const auto primaryMembers = Children(clang_getCursorDefinition(primary));
            const auto lexical = Children(member);
            if (std::ranges::any_of(lexical, [](CXCursor child) {
                const auto kind = clang_getCursorKind(child);
                return kind == CXCursor_CXXMethod || kind == CXCursor_FunctionTemplate || kind == CXCursor_FieldDecl;
            })) {
                continue;
            }
            if (std::ranges::any_of(primaryMembers, [](CXCursor child) { return clang_getCursorKind(child) == CXCursor_CXXFinalAttr; })) {
                skipped.push_back(concrete + " — the final specialization has no lexical member declarations and cannot be a base of the overload lookup probe");
                continue;
            }
            auto& names = templateLookups[concrete];
            for (const auto candidate : primaryMembers) {
                if (clang_getCXXAccessSpecifier(candidate) != CX_CXXPublic) {
                    continue;
                }
                const auto candidateKind = clang_getCursorKind(candidate);
                const auto candidateName = Text(clang_getCursorSpelling(candidate));
                if (candidateKind == CXCursor_Constructor) {
                    names.insert("Base");
                } else if (candidateKind == CXCursor_CXXMethod && Identifier(WrapperName(candidateName))) {
                    names.insert(candidateName);
                } else if (candidateKind == CXCursor_ConversionFunction && candidateName == "operator bool") {
                    names.insert(candidateName);
                } else if ((candidateKind == CXCursor_FieldDecl || candidateKind == CXCursor_VarDecl) && Identifier(candidateName)) {
                    templateData[concrete].insert(candidateName);
                }
            }
        }
    }

    void ReadInstantiations(CXIndex index, const fs::path& umbrella, const std::vector<const char*>& flags)
    {
        if (templateLookups.empty()) {
            return;
        }
        std::ostringstream probe;
        probe << "#include \"" << fs::absolute(umbrella).generic_string() << "\"\nnamespace F4ForgeTemplateLookup {\n";
        std::vector<std::string> owners;
        for (const auto& [concrete, names] : templateLookups) {
            if (names.empty() && templateData[concrete].empty()) {
                continue;
            }
            probe << "struct Lookup" << owners.size() << " : " << concrete << " {\n    using Base = " << concrete << ";\n";
            for (const auto& name : names) {
                probe << "    using Base::" << name << ";\n";
            }
            for (const auto& name : templateData[concrete]) {
                probe << "    using Field_" << name << " = decltype(Base::" << name << ");\n";
            }
            probe << "};\n";
            owners.push_back(concrete);
        }
        probe << "}\n";
        const auto source = probe.str();
        const char* filename = "F4ForgeTemplateLookup.cpp";
        CXUnsavedFile input{filename, source.data(), static_cast<unsigned long>(source.size())};
        std::unique_ptr<CXTranslationUnitImpl, decltype(&clang_disposeTranslationUnit)> unit(
            clang_parseTranslationUnit(index, filename, flags.data(), static_cast<int>(flags.size()), &input, 1,
                CXTranslationUnit_None), clang_disposeTranslationUnit);
        if (!unit) {
            throw std::runtime_error("Could not parse concrete template lookups");
        }
        CheckDiagnostics(unit.get());
        for (const auto scope : Children(clang_getTranslationUnitCursor(unit.get()))) {
            if (Text(clang_getCursorSpelling(scope)) != "F4ForgeTemplateLookup") {
                continue;
            }
            for (const auto lookup : Children(scope)) {
                const auto name = Text(clang_getCursorSpelling(lookup));
                const auto& owner = owners.at(std::stoul(name.substr(6)));
                for (const auto declaration : Children(lookup)) {
                    if (clang_getCursorKind(declaration) == CXCursor_TypeAliasDecl) {
                        const auto alias = Text(clang_getCursorSpelling(declaration));
                        if (alias.starts_with("Field_")) {
                            const auto field = alias.substr(6);
                            std::vector<CXCursor> references = Children(declaration);
                            bool resolved = false;
                            while (!references.empty()) {
                                const auto ref = references.back();
                                references.pop_back();
                                const auto target = clang_getCursorReferenced(ref);
                                const auto kind = clang_getCursorKind(target);
                                if ((kind == CXCursor_FieldDecl || kind == CXCursor_VarDecl) && Text(clang_getCursorSpelling(target)) == field) {
                                    data.Read(target, owner, field, symbols, skipped);
                                    resolved = true;
                                    break;
                                }
                                const auto nested = Children(ref);
                                references.insert(references.end(), nested.begin(), nested.end());
                            }
                            if (!resolved) {
                                skipped.push_back(owner + "::" + field + " — Clang resolved the type alias without exposing the substituted field declaration");
                            }
                        }
                        continue;
                    }
                    if (clang_getCursorKind(declaration) != CXCursor_UsingDeclaration) {
                        continue;
                    }
                    bool resolvedOverload = false;
                    for (const auto reference : Children(declaration)) {
                        const auto count = clang_getNumOverloadedDecls(reference);
                        for (unsigned indexInSet = 0; indexInSet < count; ++indexInSet) {
                            const auto member = clang_getOverloadedDecl(reference, indexInSet);
                            const auto kind = clang_getCursorKind(member);
                            if (kind == CXCursor_CXXMethod || kind == CXCursor_Constructor || kind == CXCursor_ConversionFunction) {
                                ReadMethod(member, owner);
                                resolvedOverload = true;
                            }
                        }
                    }
                    if (!resolvedOverload) {
                        skipped.push_back(owner + "::" + Text(clang_getCursorSpelling(declaration)) +
                            " — libclang exposed no substituted callable in the concrete overload set");
                    }
                }
            }
        }
    }

    void Read(CXCursor root, const fs::path& includeRoot)
    {
        for (const auto scope : Children(root)) {
            const auto name = Text(clang_getCursorSpelling(scope));
            if (clang_getCursorKind(scope) == CXCursor_Namespace && Identifier(name)) {
                CXFile file{};
                clang_getSpellingLocation(clang_getCursorLocation(scope), &file, nullptr, nullptr, nullptr);
                const auto relative = fs::absolute(Text(clang_getFileName(file))).lexically_normal().lexically_relative(includeRoot);
                if (relative.empty() || *relative.begin() == "..") {
                    continue;
                }
                if (name == "RE") {
                    events.ReadScope(scope, includeRoot);
                }
            }
        }
        ReadScope(root, {}, includeRoot);
        events.CompleteSinkPayloads();
        if (methods.empty()) {
            throw std::runtime_error("No supported CommonLibF4 methods found.");
        }
    }
};

void WriteIfChanged(const fs::path& path, const std::string& contents)
{
    std::ifstream previous(path, std::ios::binary);
    if (previous && std::string(std::istreambuf_iterator<char>(previous), {}) == contents) {
        return;
    }
    previous.close();
    auto temporary = path;
    temporary += ".tmp";
    std::ofstream output(temporary, std::ios::binary);
    output.exceptions(std::ios::badbit | std::ios::failbit);
    output << contents;
    output.close();
    fs::rename(temporary, path);
}

std::string ShortOwner(const std::string& owner)
{
    if (owner == "RE") {
        return {};
    }
    return owner.starts_with("RE::") ? owner.substr(4) : owner;
}

std::string ManagedOwner(const std::string& owner)
{
    const auto scope = ShortOwner(owner);
    if (scope.empty()) {
        return "GlobalFunctions";
    }
    const auto arguments = scope.find('<');
    if (arguments != std::string::npos) {
        std::string name;
        bool capitalize = true;
        for (const unsigned char letter : scope) {
            if (std::isalnum(letter)) {
                name.push_back(static_cast<char>(capitalize ? std::toupper(letter) : letter));
                capitalize = false;
                continue;
            }
            if (letter == '<') {
                name += "Of";
            } else if (letter == ',') {
                name += "And";
            } else if (letter == '*') {
                name += "Pointer";
            }
            capitalize = true;
        }
        return name;
    }
    return ManagedIdentifier(scope);
}

void Emit(const Catalog& catalog, const fs::path& directory, const fs::path& umbrella, const PluginHeaders& plugins)
{
    std::ostringstream native, managed, docs;
    native << "// Generated by HeaderParser.\n#include \"" << umbrella.generic_string() << "\"\n"
              "#include \"variadic_method.h\"\n#include \"AutoEventSinks.h\"\n\nnamespace f4forge {\nvoid RegisterCommonLibData(MethodRegistry& registry);\nvoid RegisterCommonLibSourceBindings(MethodRegistry& registry);\n";
    managed << "// <auto-generated/>\n#nullable enable\nnamespace F4Forge.Bridge;\n\n"
               "/// <summary>Low-level bindings to CommonLibF4. Object addresses are borrowed.</summary>\n"
               "public static class Bindings\n{\n";
    docs << "# CommonLibF4 bindings\n\n" << catalog.headerCount << " CommonLibF4 headers in the Windows x64 translation unit. "
            "Coverage refers to declarations present under the build's preprocessor configuration. Dependency headers provide types for signatures.\n\n"
            "[Events](#commonlibf4-events) · [Layouts](#record-layouts) · [Enums](#enumerations) · [Fields, variables and bases](#native-data) · "
            "[Coverage gaps](#skipped-declarations-in-scanned-scopes) · [C++ language declarations](#c-language-declarations)\n\n"
         << catalog.methods.size() << " registered methods. "
         << "Instance methods take the borrowed address of the declaring C++ subobject as their first argument. "
            "References must be non-null. Callers must respect engine lifetimes and thread requirements.\n\n"
            "Constructors and record returns produce NativeValue. Dispose owned values on the engine thread required by the type. "
            "Their Address can be borrowed as an argument until disposal. Pointers and C++ reference returns are borrowed nint values.\n\n"
            "The full signature is a stable route. The dotted wrapper name (without Bindings.) is also accepted by Invoke.\n\n"
            "| Bridge.Invoke name | C# wrapper | Result |\n|---|---|---|\n";
    std::map<std::string, int> nameCounts;
    std::map<std::string, int> legacyCounts;
    std::map<std::string, int> previousNames;
    std::map<std::string, int> previousAliases;
    std::map<std::string, std::vector<const Method*>> owners;
    std::map<std::string, std::set<std::string>> scopesByName;
    for (const auto& [route, method] : catalog.methods) {
        owners[method.owner].push_back(&method);
        scopesByName[ManagedOwner(method.owner)].insert(method.owner);
        if (method.legacy) {
            ++previousNames[ManagedOwner(method.owner) + "." + method.ManagedName()];
            ++previousAliases[ShortOwner(method.owner) + "_" + method.name];
        }
        ++nameCounts[ManagedOwner(method.owner) + "." + method.ManagedName()];
        ++legacyCounts[ShortOwner(method.owner) + "_" + method.name];
    }
    std::size_t registered = 0;
    std::string currentNamespace;
    constexpr std::size_t groupSize = 96;
    for (const auto& [scope, members] : owners) {
        const auto separator = scope.find("::");
        const auto root = scope.substr(0, separator);
        const auto managedNamespace = root == "RE" ? std::string{} : ManagedIdentifier(root);
        if (managedNamespace != currentNamespace) {
            if (!currentNamespace.empty()) {
                managed << "    }\n";
            }
            if (!managedNamespace.empty()) {
                managed << "    /// <summary>Declarations in the native " << managedNamespace << " namespace.</summary>\n"
                        << "    public static class " << managedNamespace << "\n    {\n";
            }
            currentNamespace = managedNamespace;
        }
        const auto baseName = ManagedOwner(scope);
        auto ownerName = baseName;
        if (!managedNamespace.empty()) {
            ownerName = separator == std::string::npos ? "GlobalFunctions" : ManagedOwner(scope.substr(separator + 2));
        }
        if (scopesByName.at(baseName).size() > 1 && scope.find('<') != std::string::npos) {
            ownerName += SignatureSuffix(scope);
        }
        managed << "    /// <summary>CommonLibF4 bindings for " << ownerName << ".</summary>\n"
                << "    public static class " << ownerName << "\n    {\n";
        for (const auto* entry : members) {
            if (registered % groupSize == 0) {
                if (registered != 0) {
                    native << "}\n";
                }
                native << "static void RegisterGroup" << registered << "(MethodRegistry& registry)\n{\n";
            }
            ++registered;
            const auto& method = *entry;
            const auto route = method.Route();
            const auto& owner = method.owner;
            const std::string pointer = method.isStatic ? "*" : owner + "::*";

            auto wrapper = method.ManagedName();
            const auto nameKey = baseName + "." + wrapper;
            if (nameCounts.at(nameKey) > 1 && !(method.legacy && previousNames[nameKey] == 1)) {
                wrapper += "Overload" + SignatureSuffix(route);
            }
            const auto dottedName = (managedNamespace.empty() ? "" : managedNamespace + ".") + ownerName + "." + wrapper;
            // Compiled plugins may still invoke the original native string aliases.
            auto legacyName = ShortOwner(method.owner) + "_" + method.name;
            if (legacyCounts.at(legacyName) > 1 && !(method.legacy && previousAliases[legacyName] == 1)) {
                legacyName += "_" + SignatureSuffix(route);
            }
            // Naming compound parameter types also avoids MSVC's ambiguity between
            // nested template closers and function-pointer declarators in a member cast.
            std::vector<std::string> nativeTypes;
            std::string signature;
            for (const auto& argument : method.parameters) {
                auto type = argument.type.native;
                if (type.find_first_of("(<") != std::string::npos) {
                    const auto alias = "Parameter" + std::to_string(registered) + "_" + std::to_string(nativeTypes.size());
                    native << "    using " << alias << " = " << type << ";\n";
                    type = alias;
                }
                if (!signature.empty()) {
                    signature += ", ";
                }
                signature += type;
                nativeTypes.push_back(type);
            }
            if (method.variadic) {
                signature += signature.empty() ? "..." : ", ...";
            }
            if (method.deprecated) {
                native << "#pragma warning(push)\n#pragma warning(disable: 4996)\n";
            }
            native << "    bindings::Register(registry, \"" << route << "\", \"" << legacyName << "\",\n        bindings::"
                   << (method.variadic ? "CallVariadic<" : "Call<");
            if (method.constructor) {
                native << "bindings::Construct<" << owner;
                for (const auto& type : nativeTypes) {
                    native << ", " << type;
                }
                native << ">";
            } else {
                native << "static_cast<std::type_identity_t<" << method.result.native << "> (" << pointer << ")("
                       << signature << ")" << method.qualifier << ">(&"
                       << owner << "::" << method.name << ")";
            }
            if (method.variadic) {
                native << ", " << method.result.native;
            }
            std::vector<std::pair<std::string, std::string>> arguments;
            if (!method.isStatic) {
                native << ", " << (method.isConst ? "const " : "") << (method.qualifier.find("volatile") != std::string::npos ? "volatile " : "") << owner
                       << (method.qualifier.ends_with("&&") ? "&&" : "&");
                arguments.emplace_back("nint", "self");
            }
            for (std::size_t i = 0; i < method.parameters.size(); ++i) {
                const auto& parameter = method.parameters[i];
                native << ", " << nativeTypes[i];
                arguments.emplace_back(parameter.type.managed, parameter.name);
            }
            native << ">);\n";
            if (method.deprecated) {
                native << "#pragma warning(pop)\n";
            }
            native << "    registry.Register(\"" << dottedName << "\", registry.Find(\"" << legacyName << "\"));\n";
            managed << "        /// <summary>Calls " << ownerName << "." << wrapper << ".</summary>\n";
            managed << "        public static " << method.result.managed << ' ' << wrapper << '(';
            for (std::size_t index = 0; index < arguments.size(); ++index) {
                if (index > 0) {
                    managed << ", ";
                }
                managed << arguments[index].first << ' ' << arguments[index].second;
            }
            if (method.variadic) {
                if (!arguments.empty()) {
                    managed << ", ";
                }
                managed << "params System.ReadOnlySpan<BridgeArgument> variableArguments";
            }
            managed << ") =>\n            global::F4Forge.Bridge.Bridge.";
            if (method.result.native == "void") {
                managed << "InvokeVoid";
            } else if (method.result.managed == "NativeValue") {
                managed << "InvokeValue";
            } else {
                managed << "Invoke<" << method.result.managed << ">";
            }
            managed << "(\"" << route << "\"";
            if (method.variadic) {
                managed << ", [";
                for (const auto& argument : arguments) {
                    managed << "(BridgeArgument)" << argument.second << ", ";
                }
                managed << ".. variableArguments]";
            } else {
                for (const auto& argument : arguments) {
                    managed << ", (BridgeArgument)" << argument.second;
                }
            }
            managed << ");\n\n";
            std::string documentedRoute;
            for (const char letter : route) {
                if (letter == '|') {
                    documentedRoute += '\\';
                }
                documentedRoute += letter;
            }
            docs << "| `" << documentedRoute << "` | `Bindings." << dottedName << "` | `" << method.result.managed << "` |\n";
        }
        managed << "    }\n";
    }
    native << "}\nvoid RegisterCommonLibMethods(MethodRegistry& registry)\n{\n";
    for (std::size_t first = 0; first < registered; first += groupSize) {
        native << "    RegisterGroup" << first << "(registry);\n";
    }
    native << "    RegisterCommonLibSourceBindings(registry);\n    RegisterCommonLibData(registry);\n}\n}\n";
    if (!currentNamespace.empty()) {
        managed << "    }\n";
    }
    managed << "}\n";
    std::ostringstream eventHeader;
    eventHeader << "// Generated by HeaderParser.\n#pragma once\n#include \"" << umbrella.generic_string()
                << "\"\n#include \"commonlib_event_sink.h\"\n";
    catalog.events.Emit(eventHeader, native, managed, docs);
    managed << "\npublic static partial class Events\n{\n" << plugins.events << "}\n";
    docs << "\n## Native plugin callbacks and coverage\n\n" << plugins.catalog;
    std::ostringstream dataNative;
    catalog.data.Emit(dataNative, managed, docs);
    docs << "\n## Skipped declarations in scanned scopes\n\n";
    docs << catalog.skipped.size() << " distinct declarations listed below. C++ destruction of owned values is exposed by NativeValue.Dispose().\n\n";
    for (const auto& entry : catalog.skipped) {
        docs << "- `" << entry << "`\n";
    }
    docs << "\n## C++ language declarations\n\n";
    for (const auto& entry : catalog.languageDeclarations) {
        docs << "- `" << entry << "`\n";
    }
    fs::create_directories(directory);
    WriteIfChanged(directory / "AutoRegistry.cpp", native.str());
    WriteIfChanged(directory / "AutoData.cpp", dataNative.str());
    WriteIfChanged(directory / "AutoEventSinks.h", eventHeader.str());
    WriteIfChanged(directory / "Bindings.g.cs", managed.str());
    WriteIfChanged(directory / "API.md", docs.str());
}

}

int main(int argc, char** argv)
{
    try {
        if (argc < 5) {
            throw std::invalid_argument("Usage: HeaderParser <umbrella-header> <CommonLibF4-include-root> <output-directory> <commonlib-library> [clang arguments]");
        }
        std::unique_ptr<void, decltype(&clang_disposeIndex)> index(clang_createIndex(0, 0), clang_disposeIndex);
        std::vector<const char*> flags(argv + 5, argv + argc);
        const auto recordRoot = fs::absolute(argv[2]).lexically_normal();
        const auto directory = fs::absolute(argv[3]);
        fs::create_directories(directory);
        const fs::path umbrella = "CommonLibHeaders.h";
        std::set<fs::path> headers;
        for (const auto& entry : fs::recursive_directory_iterator(recordRoot)) {
            if (entry.is_regular_file() && entry.path().extension() == ".h") {
                headers.insert(entry.path().lexically_relative(recordRoot));
            }
        }
        std::set<fs::path> umbrellas;
        for (const auto& entry : fs::directory_iterator(recordRoot)) {
            const auto name = entry.path().filename();
            const auto header = name / (name.string() + ".h");
            if (headers.contains(header)) {
                umbrellas.insert(header);
            }
        }
        std::ostringstream includes;
        const auto firstHeader = fs::path(argv[1]).lexically_relative(recordRoot);
        includes << "#pragma once\n#include <" << firstHeader.generic_string() << ">\n";
        umbrellas.erase(firstHeader);
        for (const auto& header : umbrellas) {
            includes << "#include <" << header.generic_string() << ">\n";
        }
        const auto umbrellaPath = directory / umbrella;
        // Compile discovered native facades before the ordinary catalog pass maps their
        // methods, arguments and results to the same routes and C# wrappers as CommonLib.
        const auto plugins = DiscoverPlugins(index.get(), recordRoot, flags);
        const auto pluginDirectory = directory / "plugins";
        fs::create_directories(pluginDirectory);
        WriteIfChanged(pluginDirectory / "NativeAPI.h", plugins.facade);
        includes << "#include \"plugins/NativeAPI.h\"\n";
        WriteIfChanged(umbrellaPath, includes.str());
        const auto inputPath = umbrellaPath.string();
        std::unique_ptr<CXTranslationUnitImpl, decltype(&clang_disposeTranslationUnit)> unit(
            clang_parseTranslationUnit(index.get(), inputPath.c_str(), flags.data(), static_cast<int>(flags.size()),
                nullptr, 0, CXTranslationUnit_DetailedPreprocessingRecord), clang_disposeTranslationUnit);
        if (!unit) {
            throw std::runtime_error("libclang could not parse the translation unit.");
        }
        CheckDiagnostics(unit.get());
        Catalog catalog;
        std::set<fs::path> included;
        clang_getInclusions(unit.get(), [](CXFile file, CXSourceLocation*, unsigned, CXClientData context) {
            static_cast<std::set<fs::path>*>(context)->insert(fs::absolute(Text(clang_getFileName(file))).lexically_normal());
        }, &included);
        for (const auto& header : headers) {
            if (!included.contains(recordRoot / header)) {
                throw std::runtime_error("Public header missing from the umbrella translation unit: " + header.generic_string());
            }
        }
        catalog.headerCount = headers.size();
        catalog.symbols = ReadLibrarySymbols(argv[4]);
        catalog.Read(clang_getTranslationUnitCursor(unit.get()), recordRoot);
        for (const auto scope : Children(clang_getTranslationUnitCursor(unit.get()))) {
            if (clang_getCursorKind(scope) != CXCursor_Namespace) {
                continue;
            }
            CXFile file{};
            clang_getSpellingLocation(clang_getCursorLocation(scope), &file, nullptr, nullptr, nullptr);
            const auto name = Text(clang_getCursorSpelling(scope));
            if (file && !name.ends_with("_bridge_detail") &&
                fs::absolute(Text(clang_getFileName(file))).lexically_normal() == pluginDirectory / "NativeAPI.h") {
                catalog.ReadScope(scope, name, pluginDirectory);
            }
        }
        catalog.ReadInstantiations(index.get(), umbrellaPath, flags);
        std::ranges::sort(catalog.skipped);
        catalog.skipped.erase(std::unique(catalog.skipped.begin(), catalog.skipped.end()), catalog.skipped.end());
        Emit(catalog, argv[3], umbrella, plugins);
        std::cout << "Generated " << catalog.methods.size() << " methods and " << catalog.events.Size()
                  << " event payloads; skipped " << catalog.skipped.size() << " declarations.\n";
        return 0;
    } catch (const std::exception& error) {
        std::cerr << error.what() << '\n';
        return 1;
    }
}
