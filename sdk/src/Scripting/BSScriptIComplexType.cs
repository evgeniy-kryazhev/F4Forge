namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::IComplexType</c>.</summary>
public sealed class BSScriptIComplexType : CommonLibObject
{
    internal BSScriptIComplexType(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIComplexType? FromHandle(nint address) => address == 0 ? null : new BSScriptIComplexType(address);

    /// <summary><c>RE::BSScript::IComplexType::GetRawType() const</c></summary>
    public uint GetRawType() =>
        Bindings.BSScriptIComplexType.GetRawType(Handle);

    /// <summary><c>RE::BSScript::IComplexType::IsObject() const</c></summary>
    public bool IsObject() =>
        Bindings.BSScriptIComplexType.IsObject(Handle);
}
