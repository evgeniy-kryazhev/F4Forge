#include "binding_types.h"
#include "clang_helpers.h"
#include "managed_name.h"

#include <map>

bool Identifier(const std::string& name)
{
    return !name.empty() && (name.front() < '0' || name.front() > '9')
        && name.find_first_not_of("abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ_0123456789") == std::string::npos;
}

bool GameRecord(CXCursor record)
{
    const auto kind = clang_getCursorKind(record);
    if (kind != CXCursor_ClassDecl && kind != CXCursor_StructDecl) {
        return false;
    }
    const auto scope = clang_getCursorSemanticParent(record);
    return clang_getCursorKind(scope) == CXCursor_Namespace && Text(clang_getCursorSpelling(scope)) == "RE"
        && clang_getCursorKind(clang_getCursorSemanticParent(scope)) == CXCursor_TranslationUnit
        && clang_Cursor_isNull(clang_getSpecializedCursorTemplate(record))
        && Identifier(Text(clang_getCursorSpelling(record)));
}

std::optional<Type> LegacyType(CXType original, bool result)
{
    const auto type = clang_getCanonicalType(original);
    switch (type.kind) {
    case CXType_Void: return Type{"void", "void"};
    case CXType_Bool: return Type{"bool", "bool"};
    case CXType_Int: return Type{"int", "int"};
    case CXType_UInt: return Type{"unsigned int", "uint"};
    case CXType_Float: return Type{"float", "float"};
    case CXType_Enum: {
        const auto declaration = clang_getTypeDeclaration(type);
        const auto scope = clang_getCursorSemanticParent(declaration);
        const auto enumName = Text(clang_getCursorSpelling(declaration));
        if (!Identifier(enumName)) {
            return std::nullopt;
        }
        std::string qualified = "RE::";
        if (GameRecord(scope) && clang_getCXXAccessSpecifier(declaration) == CX_CXXPublic) {
            qualified += Text(clang_getCursorSpelling(scope)) + "::";
        } else if (clang_getCursorKind(scope) != CXCursor_Namespace || Text(clang_getCursorSpelling(scope)) != "RE"
            || clang_getCursorKind(clang_getCursorSemanticParent(scope)) != CXCursor_TranslationUnit) {
            return std::nullopt;
        }
        const auto underlying = clang_getCanonicalType(clang_getEnumDeclIntegerType(declaration));
        if (underlying.kind != CXType_Int && underlying.kind != CXType_UInt) {
            return std::nullopt;
        }
        return Type{qualified + enumName, underlying.kind == CXType_Int ? "int" : "uint"};
    }
    case CXType_LValueReference:
        if (result) {
            return std::nullopt;
        }
        [[fallthrough]];
    case CXType_Pointer: {
        const auto object = clang_getCanonicalType(clang_getPointeeType(type));
        const auto record = clang_getTypeDeclaration(object);
        if (!GameRecord(record) || clang_isVolatileQualifiedType(object)) {
            return std::nullopt;
        }
        std::string name = clang_isConstQualifiedType(object) ? "const RE::" : "RE::";
        name += Text(clang_getCursorSpelling(record));
        name += type.kind == CXType_Pointer ? "*" : "&";
        return Type{name, "nint"};
    }
    default: return std::nullopt;
    }
}

std::string NativeTypeName(CXType type, CXCursor context)
{
    const auto policy = clang_getCursorPrintingPolicy(context);
    const auto name = Text(clang_getFullyQualifiedName(type, policy, 0));
    clang_PrintingPolicy_dispose(policy);
    return name;
}

std::optional<Type> MapType(CXType original, bool result, CXCursor context)
{
    if (auto legacy = LegacyType(original, result)) {
        return legacy;
    }
    const auto type = clang_getCanonicalType(original);
    const auto native = NativeTypeName(type, context);
    if (native.find("(anonymous") != std::string::npos || native.find("(unnamed") != std::string::npos) {
        return std::nullopt;
    }
    std::string managed;
    switch (type.kind) {
    case CXType_Char_S:
    case CXType_SChar:
        managed = "sbyte";
        break;
    case CXType_Char_U:
    case CXType_UChar:
        managed = "byte";
        break;
    case CXType_Short:
        managed = "short";
        break;
    case CXType_WChar:
    case CXType_Char16:
    case CXType_UShort:
        managed = "ushort";
        break;
    case CXType_Long:
        managed = "int";
        break;
    case CXType_Char32:
    case CXType_ULong:
        managed = "uint";
        break;
    case CXType_LongLong:
        managed = "long";
        break;
    case CXType_ULongLong:
        managed = "ulong";
        break;
    case CXType_Double:
    case CXType_LongDouble:
        managed = "double";
        break;
    case CXType_ConstantArray:
    case CXType_IncompleteArray: {
        if (result) {
            return std::nullopt;
        }
        return Type{"std::decay_t<" + native + ">", "nint"};
    }
    case CXType_NullPtr:
    case CXType_Pointer:
    case CXType_RValueReference:
    case CXType_LValueReference:
        managed = "nint";
        break;
    case CXType_Record:
        if ((clang_Type_getSizeOf(type) < 0 && clang_Type_getNumTemplateArguments(type) < 0) ||
            clang_CXXRecord_isAbstract(clang_getTypeDeclaration(type))) {
            return std::nullopt;
        }
        managed = result ? "NativeValue" : "nint";
        break;
    case CXType_Enum: {
        const auto underlying = clang_getEnumDeclIntegerType(clang_getTypeDeclaration(type));
        const auto mapped = MapType(underlying, false, context);
        if (!mapped) {
            return std::nullopt;
        }
        managed = mapped->managed;
        break;
    }
    default: return std::nullopt;
    }
    return Type{native, managed};
}

std::string WrapperName(const std::string& name)
{
    static const std::map<std::string, std::string> operators{
        {" new", "New"}, {" delete", "Delete"}, {" new[]", "NewArray"}, {" delete[]", "DeleteArray"},
        {"==", "Equal"}, {"!=", "NotEqual"}, {"[]", "Index"}, {"()", "Call"},
        {"*", "Multiply"}, {"/", "Divide"}, {"+", "Add"}, {"-", "Subtract"},
        {"%", "Modulo"}, {"<", "Less"}, {">", "Greater"}, {"<=", "LessEqual"},
        {">=", "GreaterEqual"}, {"<=>", "Compare"}, {"=", "Assign"},
        {"+=", "AddAssign"}, {"-=", "SubtractAssign"}, {"*=", "MultiplyAssign"},
        {"/=", "DivideAssign"}, {"%=", "ModuloAssign"}, {"|=", "OrAssign"},
        {"&=", "AndAssign"}, {"^=", "XorAssign"}, {"<<=", "ShiftLeftAssign"},
        {">>=", "ShiftRightAssign"}, {"++", "Increment"}, {"--", "Decrement"},
        {"!", "Not"}, {"~", "Complement"}, {"->", "Arrow"}, {"&", "And"},
        {"|", "Or"}, {"^", "Xor"}, {"<<", "ShiftLeft"}, {">>", "ShiftRight"},
        {"&&", "LogicalAnd"}, {"||", "LogicalOr"}, {",", "Comma"}
    };
    if (name.starts_with("operator")) {
        const auto entry = operators.find(name.substr(8));
        if (entry != operators.end()) {
            return "Operator" + entry->second;
        }
    }
    return ManagedIdentifier(name);
}
