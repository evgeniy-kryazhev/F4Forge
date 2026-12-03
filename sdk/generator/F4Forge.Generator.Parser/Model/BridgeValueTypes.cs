namespace F4Forge.Generator.Parser.Model;

public static class BridgeValueTypes
{
    public static NativeTypeReference Unwrap(NativeTypeReference type)
    {
        while (type.Kind is NativeTypeKind.Alias or NativeTypeKind.Qualified && type.ElementType is { } element)
        {
            type = element;
        }

        return type;
    }

    public static string? ManagedScalar(NativeTypeReference type, IReadOnlyDictionary<string, NativeType> types)
    {
        type = Unwrap(type);
        if (type.Kind == NativeTypeKind.Enum && type.DeclarationName is { } name &&
            types.GetValueOrDefault(name)?.UnderlyingType is { } underlying)
        {
            type = Unwrap(underlying);
        }

        // The managed wire types follow the Windows x64 ABI.
        return type.PrimitiveKind switch
        {
            NativePrimitiveKind.Void => "void",
            NativePrimitiveKind.Bool => "bool",
            NativePrimitiveKind.Char or NativePrimitiveKind.SignedChar => "sbyte",
            NativePrimitiveKind.UnsignedChar => "byte",
            NativePrimitiveKind.Short => "short",
            NativePrimitiveKind.UnsignedShort or NativePrimitiveKind.WideChar or NativePrimitiveKind.Char16 => "ushort",
            NativePrimitiveKind.Int or NativePrimitiveKind.Long => "int",
            NativePrimitiveKind.UnsignedInt or NativePrimitiveKind.UnsignedLong or NativePrimitiveKind.Char32 => "uint",
            NativePrimitiveKind.LongLong => "long",
            NativePrimitiveKind.UnsignedLongLong => "ulong",
            NativePrimitiveKind.Float => "float",
            NativePrimitiveKind.Double => "double",
            _ => null,
        };
    }

    public static string? ManagedMethodValue(
        NativeTypeReference? type, IReadOnlyDictionary<string, NativeType> types, bool isResult = false)
    {
        if (type is null)
        {
            return null;
        }

        type = Unwrap(type);
        return type.Kind switch
        {
            NativeTypeKind.Pointer or NativeTypeKind.Reference => "nint",
            NativeTypeKind.Array when !isResult => "nint",
            NativeTypeKind.Primitive when type.PrimitiveKind == NativePrimitiveKind.NullPtr => "nint",
            NativeTypeKind.Class or NativeTypeKind.Struct or NativeTypeKind.Union => isResult ? "NativeValue" : "nint",
            _ => ManagedScalar(type, types),
        };
    }
}
