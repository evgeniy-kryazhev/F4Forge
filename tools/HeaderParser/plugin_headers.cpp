#include "plugin_headers.h"
#include "binding_types.h"
#include "clang_helpers.h"
#include "managed_name.h"
#include <algorithm>
#include <functional>
#include <map>
#include <memory>
#include <set>
#include <sstream>
#include <stdexcept>

namespace fs = std::filesystem;

namespace {
using Unit = std::unique_ptr<CXTranslationUnitImpl, decltype(&clang_disposeTranslationUnit)>;

Unit Parse(CXIndex index, const std::string& path, std::vector<const char*>& flags, CXUnsavedFile* source = nullptr)
{
    return Unit(clang_parseTranslationUnit(index, path.c_str(), flags.data(), static_cast<int>(flags.size()),
        source, source ? 1 : 0, CXTranslationUnit_DetailedPreprocessingRecord), clang_disposeTranslationUnit);
}

std::string FirstError(CXTranslationUnit unit)
{
    if (!unit) {
        return "Clang could not create a translation unit";
    }
    for (unsigned i = 0; i < clang_getNumDiagnostics(unit); ++i) {
        const auto diagnostic = clang_getDiagnostic(unit, i);
        const auto severity = clang_getDiagnosticSeverity(diagnostic);
        const auto message = Text(clang_getDiagnosticSpelling(diagnostic));
        clang_disposeDiagnostic(diagnostic);
        if (severity >= CXDiagnostic_Error) {
            return message;
        }
    }
    return {};
}

std::string Name(CXCursor cursor) { return Text(clang_getCursorSpelling(cursor)); }
std::string Spelling(CXType type) { return Text(clang_getTypeSpelling(type)); }
CXType TypeOf(CXCursor cursor) { return clang_getCanonicalType(clang_getCursorType(cursor)); }

bool FunctionPointer(CXType type)
{
    return type.kind == CXType_Pointer && clang_getPointeeType(type).kind == CXType_FunctionProto;
}

struct Arguments {
    std::string declaration;
    std::string names;
};

using CallbackParameter = std::function<std::string(CXType, const std::string&, const std::string&)>;

Arguments Parameters(CXType function, CXCursor field, const CallbackParameter& callback = {})
{
    Arguments args;
    std::vector<std::string> names;
    if (!clang_Cursor_isNull(field)) {
        auto alias = clang_getCursorKind(field) == CXCursor_FunctionDecl ? field : clang_getTypeDeclaration(clang_getCursorType(field));
        for (auto child : Children(alias)) {
            if (clang_getCursorKind(child) == CXCursor_ParmDecl) {
                names.push_back(Name(child));
            }
        }
    }
    for (int i = 0; i < clang_getNumArgTypes(function); ++i) {
        const auto type = clang_getArgType(function, i);
        if (i > 0) {
            args.declaration += ", ";
            args.names += ", ";
        }
        auto name = i < static_cast<int>(names.size()) && Identifier(names[i]) ? names[i] : "arg" + std::to_string(i);
        // Prefix source identifiers to avoid collisions with C++ keywords and local names.
        const auto parameter = "a_" + name;
        if (FunctionPointer(type)) {
            if (!callback) {
                throw std::runtime_error("higher-order callback parameter");
            }
            args.declaration += "bool " + parameter;
            args.names += callback(clang_getPointeeType(type), name, parameter);
        } else {
            args.declaration += Spelling(type) + " " + parameter;
            args.names += parameter;
        }
    }
    if (clang_isFunctionTypeVariadic(function)) {
        throw std::runtime_error("variadic function-pointer slot");
    }
    return args;
}

class Library {
public:
    std::map<std::string, CXCursor> records;
    std::set<std::string> macros;
    std::set<std::string> unsignedConstants;
    std::string prefix;
    std::ostringstream facade, docs, events;
    std::set<std::string> tables;

    std::string Owner(const std::string& name) const
    {
        const auto stem = prefix + "_";
        return ManagedIdentifier(name.starts_with(stem) ? name.substr(stem.size()) : name);
    }

    std::string Trampoline(CXType fn, CXCursor field, const std::string& owner, const std::string& method)
    {
        const auto result = clang_getResultType(fn);
        if (result.kind == CXType_Record || FunctionPointer(result)) {
            throw std::runtime_error("callback return has no scalar bridge reply");
        }
        const auto args = Parameters(fn, field);
        const auto event = prefix + "." + owner + "." + method;
        const auto failure = prefix + "_RESULT_CALLBACK_FAILED";
        events << "    /// <summary>Synchronous native callback " << event << ".</summary>\n"
               << "    public const string " << prefix << "_" << owner << "_" << method << " = \"" << event << "\";\n";
        docs << "- Callback " << event << "(" << args.declaration << ") returns " << Spelling(result) << ".\n";
        return "+[](" + args.declaration + ") noexcept -> " + Spelling(result) +
            " { return f4forge::plugins::Notify<" + Spelling(result) + ">(\"" + event + "\", " +
            (macros.contains(failure) ? failure : "0") + (args.names.empty() ? "" : ", ") + args.names + "); }";
    }

    Arguments CallParameters(CXType fn, CXCursor declaration, const std::string& owner)
    {
        return Parameters(fn, declaration, [&](CXType callback, const std::string& name, const std::string& enabled) {
            // A callback parameter is an enable flag on the wire. Only the native facade supplies a code address.
            const auto method = ManagedIdentifier(Name(declaration)) + ManagedIdentifier(name);
            return "(" + enabled + " ? " + Trampoline(callback, clang_getNullCursor(), owner, method) + " : nullptr)";
        });
    }

    void EmitTable(const std::string& record, const std::string& path, std::string guard)
    {
        if (!tables.insert(record).second) {
            return;
        }
        const auto owner = Owner(record);
        std::ostringstream functions;
        for (auto field : Children(records.at(record))) {
            if (clang_getCursorKind(field) != CXCursor_FieldDecl) {
                continue;
            }
            const auto type = TypeOf(field);
            const auto member = Name(field);
            if (type.kind == CXType_Pointer && clang_getPointeeType(type).kind == CXType_Record) {
                const auto child = Name(clang_getTypeDeclaration(clang_getPointeeType(type)));
                if (records.contains(child)) {
                    const auto next = path + "->" + member;
                    EmitTable(child, next, guard + " || !" + next);
                }
            }
            if (!FunctionPointer(type)) {
                continue;
            }
            const auto fn = clang_getPointeeType(type);
            try {
                const auto args = CallParameters(fn, field, owner);
                const auto result = Spelling(clang_getResultType(fn));
                functions << "inline " << result << " " << ManagedIdentifier(member) << "(" << args.declaration << ")\n{\n"
                          << "    auto* table = ::" << prefix << "_bridge_detail::Get();\n"
                          << "    if (" << guard << " || !" << path << "->" << member << ") {\n"
                          << "        throw std::runtime_error(\"Unavailable plugin operation: " << prefix << "." << owner << "." << member << "\");\n"
                          << "    }\n    return " << path << "->" << member << "(" << args.names << ");\n}\n";
            } catch (const std::runtime_error& error) {
                docs << "- Omitted " << record << "." << member << " (" << error.what() << ")\n";
            }
        }
        facade << "namespace " << prefix << "::" << owner << " {\n" << functions.str() << "}\n";
    }

    void EmitRecord(const std::string& record, CXCursor declaration)
    {
        const auto owner = Owner(record);
        facade << "namespace " << prefix << "::" << owner << " {\n"
               << "inline ::" << record << " Create() { return {}; }\n";
        for (auto field : Children(declaration)) {
            if (clang_getCursorKind(field) != CXCursor_FieldDecl) {
                continue;
            }
            const auto name = Name(field);
            const auto method = ManagedIdentifier(name);
            const auto type = TypeOf(field);
            if (FunctionPointer(type)) {
                const auto fn = clang_getPointeeType(type);
                try {
                    const auto thunk = Trampoline(fn, field, owner, method);
                    facade << "inline void Enable" << method << "(::" << record << "& value, bool enabled)\n{\n"
                           << "    value." << name << " = enabled ? " << thunk << " : nullptr;\n}\n";
                } catch (const std::runtime_error& error) {
                    docs << "- Omitted " << record << "." << name << " (" << error.what() << ")\n";
                }
            } else if (type.kind != CXType_ConstantArray && Identifier(name)) {
                const auto spelling = Spelling(type);
                facade << "inline " << spelling << " Get" << method << "(const ::" << record << "& value) { return value." << name << "; }\n";
                if (!clang_isConstQualifiedType(type)) {
                    facade << "inline void Set" << method << "(::" << record << "& value, " << spelling
                           << " field) { value." << name << " = field; }\n";
                }
            } else {
                docs << "- Omitted " << record << "." << name << " (array or unnamed field)\n";
            }
        }
        facade << "}\n";
    }
};

void EmitGetter(Library& lib, const std::string& symbol, CXCursor getter)
{
    const auto signature = TypeOf(getter);
    const auto result = clang_getCanonicalType(clang_getCursorResultType(getter));
    const auto count = clang_getNumArgTypes(signature);
    if (result.kind != CXType_Pointer || clang_getPointeeType(result).kind != CXType_Record ||
        (count != 0 && !(count == 1 && clang_getArgType(signature, 0).kind == CXType_UInt))) {
        throw std::runtime_error(symbol + ": expected a table getter with zero arguments or one uint32_t ABI version");
    }
    const auto record = Name(clang_getTypeDeclaration(clang_getPointeeType(result)));
    if (!lib.records.contains(record)) {
        throw std::runtime_error(symbol + ": missing table definition for " + record);
    }
    std::string version;
    if (count == 1) {
        version = lib.prefix + "_ABI_VERSION";
        if (!lib.macros.contains(version)) {
            throw std::runtime_error(symbol + ": missing " + version + " in public headers");
        }
    }
    lib.facade << "namespace " << lib.prefix << "_bridge_detail {\n"
               << "inline auto Get() { return f4forge::plugins::Resolve<decltype(&::" << symbol << ")>(\"" << symbol
               << "\", [](auto getter) { return getter(" << version << "); }); }\n}\n"
               << "namespace " << lib.prefix << "::Host {\ninline bool IsAvailable() { return ::"
               << lib.prefix << "_bridge_detail::Get() != nullptr; }\n}\n";
    lib.EmitTable(record, "table", "!table");
}

void ReadLibrary(CXTranslationUnit unit, const fs::path& root, const std::string& libraryName, const std::string& includes, PluginHeaders& output)
{
    Library lib;
    std::map<std::string, CXCursor> getters;
    std::map<std::string, CXCursor> exports;
    for (auto cursor : Children(clang_getTranslationUnitCursor(unit))) {
        CXFile file{};
        clang_getSpellingLocation(clang_getCursorLocation(cursor), &file, nullptr, nullptr, nullptr);
        if (!file) {
            continue;
        }
        const auto relative = fs::absolute(Text(clang_getFileName(file))).lexically_normal().lexically_relative(root);
        if (relative.empty() || *relative.begin() == "..") {
            continue;
        }
        const auto name = Name(cursor);
        const auto kind = clang_getCursorKind(cursor);
        if (kind == CXCursor_StructDecl && clang_isCursorDefinition(cursor) && Identifier(name)) {
            lib.records[name] = cursor;
        } else if (kind == CXCursor_MacroDefinition) {
            lib.macros.insert(name);
            CXToken* tokens{};
            unsigned count{};
            clang_tokenize(unit, clang_getCursorExtent(cursor), &tokens, &count);
            if (count == 2 && clang_getTokenKind(tokens[1]) == CXToken_Literal) {
                const auto literal = Text(clang_getTokenSpelling(unit, tokens[1]));
                if (literal.ends_with('u') || literal.ends_with('U')) {
                    lib.unsignedConstants.insert(name);
                }
            }
            clang_disposeTokens(unit, tokens, count);
        } else if (kind == CXCursor_FunctionDecl && clang_getCursorLinkage(cursor) == CXLinkage_External &&
            !clang_Cursor_isFunctionInlined(cursor)) {
            if (name.ends_with("_GetAPI")) {
                getters[name] = cursor;
            } else {
                exports[name] = cursor;
            }
        }
    }
    if (getters.empty() && exports.empty()) {
        output.catalog += "- " + libraryName + ": no externally linked functions in the C-compatible public headers.\n";
        return;
    }
    if (getters.size() > 1) {
        throw std::runtime_error(root.string() + ": ambiguous API table exports");
    }
    lib.facade << includes;
    if (!getters.empty()) {
        const auto& [symbol, getter] = *getters.begin();
        lib.prefix = symbol.substr(0, symbol.size() - 7);
        EmitGetter(lib, symbol, getter);
    } else {
        auto name = libraryName;
        std::ranges::replace_if(name, [](unsigned char c) { return !std::isalnum(c); }, '_');
        lib.prefix = ManagedIdentifier(name);
        if (!Identifier(lib.prefix)) {
            throw std::runtime_error("Invalid plugin namespace from " + libraryName);
        }
    }
    for (const auto& [symbol, declaration] : exports) {
        try {
            const auto args = lib.CallParameters(TypeOf(declaration), declaration, "Exports");
            const auto result = clang_getCanonicalType(clang_getCursorResultType(declaration));
            if (FunctionPointer(result)) {
                throw std::runtime_error("untyped executable address cannot be returned over the bridge");
            }
            lib.facade << "namespace " << lib.prefix << "::Exports {\ninline " << Spelling(result) << " " << symbol
                       << "(" << args.declaration << ")\n{\n"
                       << "    auto fn = f4forge::plugins::Resolve<decltype(&::" << symbol << ")>(\"" << symbol
                       << "\", [](auto address) { return address; });\n"
                       << "    if (!fn) { throw std::runtime_error(\"Unavailable plugin export: " << symbol << "\"); }\n"
                       << "    return fn(" << args.names << ");\n}\n}\n";
        } catch (const std::runtime_error& error) {
            lib.docs << "- Omitted " << symbol << " (" << error.what() << ")\n";
        }
    }
    lib.facade << "namespace " << lib.prefix << " { enum class Constants : unsigned int {\n";
    for (const auto& constant : lib.unsignedConstants) {
        if (constant.starts_with(lib.prefix + "_")) {
            lib.facade << "    " << constant.substr(lib.prefix.size() + 1) << " = " << constant << ",\n";
        }
    }
    lib.facade << "}; }\n";
    for (const auto& [name, declaration] : lib.records) {
        if (!lib.tables.contains(name)) {
            lib.EmitRecord(name, declaration);
        }
    }
    output.facade += lib.facade.str();
    output.catalog += lib.docs.str();
    output.events += lib.events.str();
}
}

PluginHeaders DiscoverPlugins(CXIndex index, const fs::path& commonInclude, const std::vector<const char*>& clangFlags)
{
    PluginHeaders output;
    output.facade = "#pragma once\n#include \"plugin_api.h\"\n#include <stdexcept>\n";
    const auto common = commonInclude.parent_path();
    std::set<fs::path> libraries;
    for (const auto& library : fs::directory_iterator(common.parent_path())) {
        if (library.is_directory() && library.path() != common) {
            libraries.insert(library.path());
        }
    }
    for (const auto& library : libraries) {
        const auto root = fs::is_directory(library / "include") ? library / "include" : library;
        const auto includeFlag = "-I" + root.string();
        std::vector<const char*> flags{"-x", "c", "-std=c17", "--target=x86_64-pc-windows-msvc", "-ffreestanding", includeFlag.c_str()};
        for (const char* flag : clangFlags) {
            if (std::string_view(flag).starts_with("-resource-dir=")) {
                flags.push_back(flag);
            }
        }
        std::set<fs::path> headers;
        for (const auto& file : fs::recursive_directory_iterator(root)) {
            if (file.is_regular_file() && file.path().extension() == ".h") {
                headers.insert(file.path());
            }
        }
        std::string includes;
        for (const auto& header : headers) {
            auto unit = Parse(index, header.string(), flags);
            if (FirstError(unit.get()).empty()) {
                includes += "#include <" + header.lexically_relative(root).generic_string() + ">\n";
            }
        }
        const auto virtualPath = (root / "F4ForgePluginInput.c").string();
        CXUnsavedFile source{virtualPath.c_str(), includes.c_str(), static_cast<unsigned long>(includes.size())};
        auto unit = Parse(index, virtualPath, flags, &source);
        if (const auto error = FirstError(unit.get()); !error.empty()) {
            throw std::runtime_error(library.string() + ": " + error);
        }
        ReadLibrary(unit.get(), root, library.filename().string(), includes, output);
    }
    return output;
}
