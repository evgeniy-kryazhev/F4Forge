#include "data_catalog.h"
#include "binding_types.h"
#include "clang_helpers.h"
#include "managed_name.h"

#include <algorithm>
#include <sstream>

namespace {

// Escape punctuation injectively. Native identifiers (including underscores) and
// nested or specialized owners must keep distinct managed names.
std::string ScopeName(const std::string& native)
{
    constexpr char digits[] = "0123456789ABCDEF";
    std::string result;
    for (std::size_t i = 0; i < native.size(); ++i) {
        const auto letter = static_cast<unsigned char>(native[i]);
        if (native.compare(i, 2, "::") == 0) {
            result += "__";
            ++i;
            continue;
        }
        if (std::isalnum(letter)) {
            result += static_cast<char>(letter);
        } else {
            result += '_';
            result += digits[letter >> 4];
            result += digits[letter & 15];
        }
    }
    return result;
}

std::string UnsignedLiteral(CXCursor value, const std::string& type)
{
    if (type == "byte" || type == "ushort" || type == "uint" || type == "ulong") {
        return std::to_string(clang_getEnumConstantDeclUnsignedValue(value));
    }
    return std::to_string(clang_getEnumConstantDeclValue(value));
}

}

void DataCatalog::ReadLayout(CXCursor record, const std::string& name)
{
    const auto type = clang_getCursorType(record);
    const auto size = clang_Type_getSizeOf(type);
    if (size >= 0) {
        layouts_.try_emplace(name, size, clang_Type_getAlignOf(type));
    }
}

void DataCatalog::Read(CXCursor cursor, const std::string& owner, const std::string& name,
    const std::set<std::string>& symbols, std::vector<std::string>& skipped)
{
    const auto kind = clang_getCursorKind(cursor);
    const auto path = owner + "::" + name;
    const auto access = clang_getCXXAccessSpecifier(cursor);
    const auto skip = [&](const std::string& reason) {
        skipped.push_back(path + " — " + reason);
    };
    if (access == CX_CXXPrivate || access == CX_CXXProtected) {
        skip(access == CX_CXXPrivate ? "private member; C++ access rules prohibit external access"
                                    : "protected member; external callers have no derived-class access");
        return;
    }
    if (kind == CXCursor_CXXBaseSpecifier) {
        const auto type = clang_getCanonicalType(clang_getCursorType(cursor));
        const auto base = NativeTypeName(type, cursor);
        const auto method = "Base_" + ScopeName(base);
        members_.try_emplace(owner + "::" + method, Member{owner, method, base, {}, true, false, false, true});
        return;
    }
    if (kind == CXCursor_EnumDecl) {
        if (!clang_isCursorDefinition(cursor)) {
            if (clang_Cursor_isNull(clang_getCursorDefinition(cursor))) {
                skip("opaque enum; enumerators are absent from the headers");
            }
            return;
        }
        const auto underlying = MapType(clang_getEnumDeclIntegerType(cursor), false, cursor);
        if (!underlying) {
            skip("enum underlying type has no managed integer representation");
            return;
        }
        Enumeration enumeration{underlying->managed, {}};
        auto enumName = name;
        for (const auto value : Children(cursor)) {
            if (clang_getCursorKind(value) == CXCursor_EnumConstantDecl) {
                const auto enumerator = Text(clang_getCursorSpelling(value));
                enumeration.values.emplace(enumerator, UnsignedLiteral(value, enumeration.underlying));
                if (!Identifier(enumName)) {
                    enumName = "AnonymousEnum_" + enumerator;
                }
            }
        }
        if (!Identifier(enumName)) {
            skip("unnamed empty enum provides no enumerators");
            return;
        }
        enums_.try_emplace(owner + "::" + enumName, std::move(enumeration));
        return;
    }
    if (!Identifier(name)) {
        skip("unnamed data member; no C++ member expression designates its storage");
        return;
    }
    const bool instance = kind == CXCursor_FieldDecl;
    if (!instance && clang_Cursor_isNull(clang_getCursorDefinition(cursor)) &&
        !symbols.contains(Text(clang_Cursor_getMangling(cursor)))) {
        skip("no storage definition in the headers or linked CommonLibF4 archive");
        return;
    }
    auto type = clang_getCanonicalType(clang_getCursorType(cursor));
    if (type.kind == CXType_LValueReference || type.kind == CXType_RValueReference) {
        type = clang_getCanonicalType(clang_getPointeeType(type));
    }
    if (owner == "RE::VTABLE" && kind == CXCursor_VarDecl) {
        const auto record = clang_getTypeDeclaration(type);
        const auto scope = clang_getCursorSemanticParent(record);
        const auto element = clang_Type_getTemplateArgumentAsType(type, 0);
        if (Text(clang_getCursorSpelling(record)) == "array" && Text(clang_getCursorSpelling(scope)) == "std" &&
            element.kind != CXType_Invalid && Text(clang_getTypeSpelling(clang_getCanonicalType(element))) == "REL::ID") {
            vtableNames_.insert(name);
        }
    }
    auto typeName = Text(clang_getTypeSpelling(type));
    if (typeName.find("(anonymous") != std::string::npos || typeName.find("(unnamed") != std::string::npos) {
        typeName = "decltype(" + owner + "::" + name + ")";
    }
    const auto scalarType = MapType(type, true, cursor);
    std::string scalar;
    if (scalarType && type.kind != CXType_Record && type.kind != CXType_NullPtr && !clang_isVolatileQualifiedType(type)) {
        scalar = scalarType->managed;
    }
    const bool bitField = instance && clang_Cursor_isBitField(cursor);
    if (bitField && scalar.empty()) {
        skip("bit-field has no address and its qualified type has no scalar wire representation: " + typeName);
        return;
    }
    members_.try_emplace(path, Member{owner, name, typeName, scalar, instance, !clang_isConstQualifiedType(type), bitField, false});
}

void DataCatalog::EmitVTables(std::ostream& native, std::ostream& managed, std::ostream& docs) const
{
    native << R"(
struct VTableEntry {
    std::wstring_view name;
    std::span<const REL::ID> ids;
};
)";
    native << "static constexpr std::array<VTableEntry, " << vtableNames_.size() << "> vtables{{\n";
    // The set's ordinal ordering is also the runtime ordering for these ASCII identifiers.
    for (const auto& name : vtableNames_) {
        native << "    {L\"" << name << "\", RE::VTABLE::" << name << "},\n";
    }
    native << R"(}};

static const void* ResolveVTableAddress(const wchar_t* name, int tableIndex)
{
    if (!name || tableIndex < 0) {
        return nullptr;
    }
    const std::wstring_view key{name};
    const auto entry = std::ranges::lower_bound(vtables, key, {}, &VTableEntry::name);
    if (entry == vtables.end() || entry->name != key || static_cast<std::size_t>(tableIndex) >= entry->ids.size()) {
        return nullptr;
    }
    return reinterpret_cast<const void*>(entry->ids[tableIndex].address());
}
)";
    managed << R"(
/// <summary>Generated lookup for CommonLibF4 virtual table addresses.</summary>
public static class NativeVTables
{
    /// <summary>Resolves a named RE::VTABLE array element through the loaded Address Library.</summary>
    public static unsafe nint GetAddress(string name, int tableIndex)
    {
        System.ArgumentException.ThrowIfNullOrEmpty(name);
        System.ArgumentOutOfRangeException.ThrowIfNegative(tableIndex);
        if (name.Contains('\0'))
        {
            throw new System.ArgumentException("A table name cannot contain a null character.", nameof(name));
        }
        fixed (char* characters = name)
        {
            var address = Bridge.Invoke<nint>("NativeVTables.GetAddress", (BridgeArgument)(nint)characters, (BridgeArgument)tableIndex);
            if (address == 0)
            {
                throw new System.ArgumentException($"No CommonLibF4 VTable entry exists for '{name}' at index {tableIndex}.");
            }
            return address;
        }
    }
}
)";
    docs << "\n## Virtual table addresses\n\n"
         << vtableNames_.size() << " named arrays in `RE::VTABLE`. "
         << "Use `F4Forge.Runtime.VTables.GetAddress(\"Actor\", 1)` for the borrowed address of the second table. "
            "The default index is zero. Names are case-sensitive identifiers from the native data table. "
            "Each array's extent gives its number of tables. The index selects a table, not a virtual function slot. "
            "Resolution requires the Address Library for the running game version.\n\n"
            "Generated binding: `NativeVTables.GetAddress(string name, int tableIndex)`. "
            "The route `NativeVTables.GetAddress` takes a borrowed null-terminated UTF-16 name (Pointer) and a zero-based Int32 index. "
            "The native result is a Pointer; invalid selections return zero, and the managed binding throws an argument exception.\n";
}

void DataCatalog::Emit(std::ostream& native, std::ostream& managed, std::ostream& docs) const
{
    managed << "\n#pragma warning disable CS1591\npublic static class NativeLayouts\n{\n";
    docs << "\n## Record layouts\n\n" << layouts_.size() << " complete target layouts in bytes.\n\n"
            "| Record | Size | Alignment | C# member |\n|---|---:|---:|---|\n";
    for (const auto& [path, layout] : layouts_) {
        const auto name = ScopeName(path);
        managed << "    public static (int Size, int Alignment) " << name << " => (" << layout.first << ", " << layout.second << ");\n";
        docs << "| `" << path << "` | " << layout.first << " | " << layout.second << " | `NativeLayouts." << name << "` |\n";
    }
    managed << "}\n\npublic static class NativeEnums\n{\n";
    docs << "\n## Enumerations\n\n" << enums_.size() << " enum definitions. The generated C# enums preserve the native underlying type and numeric values.\n\n";
    for (const auto& [path, enumeration] : enums_) {
        const auto name = ScopeName(path);
        docs << "- `" << path << "` → `NativeEnums." << name << "` (" << enumeration.values.size() << " enumerators)\n";
        managed << "    public enum " << name << " : " << enumeration.underlying << "\n    {\n";
        for (const auto& [member, value] : enumeration.values) {
            managed << "        @" << member << " = " << value << ",\n";
        }
        managed << "    }\n";
    }
    managed << "}\n\npublic static class NativeData\n{\n";
    const auto baseCount = std::ranges::count_if(members_, [](const auto& entry) { return entry.second.base; });
    docs << "\n## Native data\n\n" << members_.size() - baseCount << " fields and variables and " << baseCount << " base conversions. Instance access requires the declaring subobject address. "
        "Addresses of arrays and records are borrowed. Write access requires a mutable object and the engine's synchronization.\n\n"
        "| C++ declaration | C++ type | Managed accessor | Value access |\n|---|---|---|---|\n";
    native << "// Generated by HeaderParser.\n#include \"CommonLibHeaders.h\"\n#include \"generated_method.h\"\n\nnamespace f4forge {\n";
    std::ostringstream registrations;
    registrations << "void RegisterCommonLibData(MethodRegistry& registry)\n{\n";
    std::vector<const Member*> ordered;
    std::map<std::string, std::vector<std::size_t>> owners;
    for (const auto& [path, member] : members_) {
        owners[member.owner].push_back(ordered.size());
        ordered.push_back(&member);
    }
    // Bounded switches keep individual native functions small enough for MSVC.
    constexpr std::size_t chunkSize = 128;
    std::vector<std::string> routes;
    for (std::size_t first = 0; first < ordered.size(); first += chunkSize) {
        const auto chunk = std::to_string(first / chunkSize);
        std::string signature;
        for (std::size_t i = first; i < ordered.size() && i < first + chunkSize; ++i) {
            const auto& member = *ordered[i];
            signature += member.owner + "::" + member.name + ":" + member.type + "\n";
        }
        // A mismatched host must reject an obsolete slot, never resolve it to another field.
        routes.push_back("NativeData." + SignatureSuffix(signature));
        native << "static const volatile void* Data" << chunk << "(unsigned index, void* self)\n{\n    (void)self;\n    switch (index) {\n";
        for (std::size_t i = first; i < ordered.size() && i < first + chunkSize; ++i) {
            const auto& member = *ordered[i];
            if (member.bitField) {
                continue;
            }
            if (member.base) {
                native << "    case " << i - first << ": return static_cast<" << member.type << "*>(static_cast<" << member.owner << "*>(self));\n";
                continue;
            }
            const auto expression = member.instance ? "static_cast<" + member.owner + "*>(self)->" + member.name
                                                    : member.owner + "::" + member.name;
            native << "    case " << i - first << ": return ";
            if (member.instance) {
                native << "self ? std::addressof(" << expression << ") : nullptr;\n";
            } else {
                native << "std::addressof(" << expression << ");\n";
            }
        }
        native << "    default: return nullptr;\n    }\n}\n";
        registrations << "    registry.Register(\"" << routes.back() << "\", bindings::Call<&Data" << chunk << ", unsigned, void*>);\n";
    }
    for (const auto& [owner, indices] : owners) {
        const auto className = ScopeName(owner);
        managed << "    public static class " << className << "\n    {\n";
        for (const auto i : indices) {
            const auto& member = *ordered[i];
            // CLR metadata limits the encoded identifier length. Preserve the C++ spelling in API.md.
            const auto name = member.name.size() > 512 ? member.name.substr(0, 128) + "_" + SignatureSuffix(member.name) : member.name;
            const auto parameters = member.instance ? "nint self" : "";
            const auto self = member.instance ? "self" : "(nint)0";
            const auto& route = routes.at(i / chunkSize);
            std::string accessor;
            if (member.bitField) {
                const auto expression = "self." + member.name;
                const auto read = "ReadBits" + std::to_string(i);
                native << "static auto " << read << "(const " << owner << "& self) { return " << expression << "; }\n";
                const auto bitRoute = owner + "::" + member.name;
                registrations << "    registry.Register(\"" << bitRoute << ".get\", bindings::Call<&" << read << ", const " << owner << "&>);\n";
                managed << "        public static " << member.scalar << " Read_" << name
                    << "(nint self) => Bridge.Invoke<" << member.scalar << ">(\"" << bitRoute << ".get\", (BridgeArgument)self);\n";
                if (member.writable) {
                    const auto write = "WriteBits" + std::to_string(i);
                    native << "static void " << write << "(" << owner << "& self, decltype(" << expression << ") value) { " << expression << " = value; }\n";
                    registrations << "    registry.Register(\"" << bitRoute << ".set\", bindings::Call<&" << write
                        << ", " << owner << "&, decltype(" << owner << "::" << member.name << ")>);\n";
                    managed << "        public static void Write_" << name << "(nint self, " << member.scalar << " value) => Bridge.InvokeVoid(\"" << bitRoute << ".set\", (BridgeArgument)self, (BridgeArgument)value);\n";
                }
                accessor = "Read_" + name;
            } else {
                managed << "        public static nint Address_" << name << "(" << parameters << ") => Address(\"" << route << "\", " << i % chunkSize << ", " << self << ", " << (member.instance ? "true" : "false") << ");\n";
                accessor = "Address_" + name;
                if (!member.scalar.empty()) {
                    const auto address = "Address_" + name + "(" + (member.instance ? "self" : "") + ")";
                    managed << "        public static " << member.scalar << " Read_" << name << "(" << parameters << ") => Read<" << member.scalar << ">(" << address << ");\n";
                    if (member.writable) {
                        managed << "        public static void Write_" << name << "(" << (member.instance ? "nint self, " : "") << member.scalar << " value) => Write(" << address << ", value);\n";
                    }
                }
            }
            docs << "| `" << owner << "::" << member.name << "` | `" << member.type << "` | `NativeData." << className << "." << accessor << "` | ";
            if (member.scalar.empty()) {
                docs << (member.base ? "adjusted base-subobject address" : "borrowed native storage");
            } else {
                docs << "`Read_" << name << "`";
                if (member.writable) {
                    docs << ", `Write_" << name << "`";
                } else {
                    docs << " (const)";
                }
            }
            docs << " |\n";
        }
        managed << "    }\n";
    }
    managed << R"(    private static nint Address(string route, uint index, nint self, bool instance)
    {
        if (instance && self == 0)
        {
            throw new System.ArgumentNullException(nameof(self));
        }
        var address = Bridge.Invoke<nint>(route, (BridgeArgument)index, (BridgeArgument)self);
        if (address == 0)
        {
            throw new System.InvalidOperationException("The native data address is unavailable.");
        }
        return address;
    }

    private static unsafe T Read<T>(nint address) where T : unmanaged =>
        System.Runtime.CompilerServices.Unsafe.ReadUnaligned<T>((void*)address);

    private static unsafe void Write<T>(nint address, T value) where T : unmanaged =>
        System.Runtime.CompilerServices.Unsafe.WriteUnaligned((void*)address, value);
}
#pragma warning restore CS1591
)";
    EmitVTables(native, managed, docs);
    native << registrations.str()
           << "    registry.Register(\"NativeVTables.GetAddress\", bindings::Call<&ResolveVTableAddress, const wchar_t*, int>);\n}\n}\n";
}
