using System.Text.Json.Serialization;

namespace F4Forge.Generator.Parser.Model;

public sealed record NativeLibraryModel(
    IReadOnlyList<NativeType> Types,
    IReadOnlyList<NativeMethod> Methods,
    IReadOnlyList<NativeVariable> Variables,
    IReadOnlyList<NativeEvent> Events,
    IReadOnlyList<string> Diagnostics)
{
    [JsonIgnore]
    public NativeCompatibilityAbi? CompatibilityAbi { get; init; }

    public IReadOnlyDictionary<string, NativeValueTraits> ExternalValueTypes { get; init; } =
        new Dictionary<string, NativeValueTraits>(StringComparer.Ordinal);
}

public sealed record NativeValueTraits(bool HasNothrowDestruction, bool HasCopyConstruction);

public sealed record NativeSourceLocation(string? File, int Line, int Column);

public enum NativeAccess
{
    Unspecified,
    Public,
    Protected,
    Private,
}

public enum NativeTypeKind
{
    Class,
    Struct,
    Union,
    Enum,
    Alias,
    Primitive,
    Pointer,
    Reference,
    Array,
    Qualified,
    Function,
    TemplateParameter,
    Unresolved,
}

public enum NativePrimitiveKind
{
    Void,
    Bool,
    Char,
    SignedChar,
    UnsignedChar,
    WideChar,
    Char16,
    Char32,
    Short,
    UnsignedShort,
    Int,
    UnsignedInt,
    Long,
    UnsignedLong,
    LongLong,
    UnsignedLongLong,
    Float,
    Double,
    NullPtr,
}

/// <summary>
/// A type as reported by the parser, including its structure when available.
/// </summary>
public sealed record NativeTypeReference(string Spelling, NativeTypeKind Kind)
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NativePrimitiveKind? PrimitiveKind { get; init; }
    public string? DeclarationName { get; init; }
    public NativeAccess Access { get; init; }
    public NativeTypeReference? ElementType { get; init; }
    public int? ArrayLength { get; init; }
    public string? Qualifier { get; init; }
    public NativeFunctionType? Function { get; init; }
    public string? TemplateName { get; init; }
    public IReadOnlyList<NativeTemplateArgument> TemplateArguments { get; init; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public bool HasCompilerResolvedName { get; init; }
}

public sealed record NativeTemplateArgument(string Spelling, NativeTypeReference? Type)
{
    public NativeTypeReference? ValueType { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TemplateDeclaration { get; init; }
}

public sealed record NativeFunctionType(
    NativeTypeReference ReturnType,
    IReadOnlyList<NativeTypeReference> ParameterTypes,
    string CallingConvention)
{
    public bool IsVariadic { get; init; }
    /// <summary>Whether the function pointer has a nonthrowing function type.</summary>
    public bool IsNoexcept { get; init; }
}

public sealed record NativeType(
    string Name,
    string QualifiedName,
    string? DeclaringType,
    NativeTypeKind Kind,
    NativeAccess Access,
    NativeSourceLocation Location)
{
    // CppAst does not distinguish an empty enum definition from a forward declaration.
    public bool? IsDefinition { get; init; }
    public bool IsAnonymous { get; init; }
    public bool IsAbstract { get; init; }
    public bool IsFinal { get; init; }
    /// <summary>Whether Clang verified public default construction and trivial destruction.</summary>
    public bool HasVerifiedDefaultConstruction { get; init; }
    public bool HasTrivialDestruction { get; init; }
    public bool HasTrivialCopyConstruction { get; init; }
    public bool HasTrivialMoveConstruction { get; init; }
    public bool HasNothrowCopyAndDestruction { get; init; }
    public bool HasNothrowDestruction { get; init; }
    public bool HasCopyConstruction { get; init; }
    public int? SizeInBytes { get; init; }
    public int? AlignmentInBytes { get; init; }
    public IReadOnlyList<NativeBaseType> Bases { get; init; } = [];
    public IReadOnlyList<NativeVariable> Fields { get; init; } = [];
    public NativeTypeReference? UnderlyingType { get; init; }
    public bool IsScopedEnum { get; init; }
    public IReadOnlyList<NativeEnumValue> EnumValues { get; init; } = [];
    public string? TemplateName { get; init; }
    public IReadOnlyList<string> TemplateParameters { get; init; } = [];
    public IReadOnlyList<NativeTemplateArgument> TemplateArguments { get; init; } = [];
}

public sealed record NativeBaseType(NativeTypeReference Type, NativeAccess Access, bool IsVirtual);

public sealed record NativeEnumValue(string Name, long Value, string? Expression);

public sealed record NativeVariable(
    string Name,
    string QualifiedName,
    NativeTypeReference Type,
    NativeAccess Access,
    NativeSourceLocation Location,
    string Storage,
    string? Initializer,
    long? OffsetInBytes,
    int? BitFieldWidth)
{
    public bool HasStorageDefinition { get; init; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NativeFunctionType? CallableSignature { get; init; }
}

public enum NativeMethodKind
{
    FreeFunction,
    MemberFunction,
    FunctionPointerField,
    Constructor,
    Destructor,
}

/// <summary>
/// A native function declaration. Location distinguishes overloads whose qualifiers CppAst does not expose.
/// </summary>
public sealed record NativeMethod(
    string Name,
    string QualifiedName,
    string? DeclaringType,
    NativeMethodKind Kind,
    NativeAccess Access,
    NativeSourceLocation Location,
    NativeTypeReference? ReturnType,
    IReadOnlyList<NativeParameter> Parameters,
    string CallingConvention,
    string Linkage)
{
    public bool IsStatic { get; init; }
    public bool IsConst { get; init; }
    public bool IsVirtual { get; init; }
    public bool IsPureVirtual { get; init; }
    public bool IsFinal { get; init; }
    public bool IsInline { get; init; }
    public bool HasBody { get; init; }
    public bool HasConcreteTemplateDefinition { get; init; }
    /// <summary>Whether C++ overload resolution must check associated constraints.</summary>
    public bool HasConstraints { get; init; }
    /// <summary>Whether a visible template pattern supplies a body for the concrete signature.</summary>
    public bool HasTemplateDefinitionPattern { get; init; }
    /// <summary>The compiler error from taking the address of the exact template instance.</summary>
    public string? TemplateInstantiationError { get; init; }
    /// <summary>Whether the exact constructor and destructor both instantiated successfully.</summary>
    public bool HasVerifiedOwnedLifetime { get; init; }
    public bool IsConversion { get; init; }
    /// <summary>Whether the declaration is a compile-time-only consteval function.</summary>
    public bool IsImmediate { get; init; }
    /// <summary>The compiler identity shared by declarations of the same overload.</summary>
    public string? DeclarationId { get; init; }
    /// <summary>The linkage name reported by Clang, independent of archive verification.</summary>
    public string? LinkageName { get; init; }
    /// <summary>The ref qualifier on the member function, independent of its parameters.</summary>
    public string? RefQualifier { get; init; }
    /// <summary>The decorated symbol present in a supplied native archive, if verified.</summary>
    public string? ArchiveSymbol { get; init; }
    public bool IsDeleted { get; init; }
    public bool IsDefaulted { get; init; }
    public bool IsVariadic { get; init; }
    /// <summary>Whether the compiler declared the method implicitly.</summary>
    public bool IsImplicit { get; init; }
    public IReadOnlyList<string> TemplateParameters { get; init; } = [];
    /// <summary>The compiler-substituted template arguments of a concrete method instance.</summary>
    public IReadOnlyList<NativeTemplateArgument> TemplateArguments { get; init; } = [];
}

public sealed record NativeParameter(string Name, NativeTypeReference Type, string? DefaultValue)
{
    /// <summary>A fixed-arity function pointer signature verified by Clang.</summary>
    public NativeFunctionType? CallbackSignature { get; init; }
}
