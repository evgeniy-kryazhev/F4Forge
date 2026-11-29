namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::StructTypeInfo</c>.</summary>
public sealed class BSScriptStructTypeInfo : CommonLibObject
{
    internal BSScriptStructTypeInfo(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptStructTypeInfo? FromHandle(nint address) => address == 0 ? null : new BSScriptStructTypeInfo(address);

    /// <summary><c>RE::BSScript::StructTypeInfo::GetName() const</c></summary>
    public nint GetName() =>
        Bindings.BSScriptStructTypeInfo.GetName(Handle);

    /// <summary><c>RE::BSScript::StructTypeInfo::GetRawType() const</c></summary>
    public uint GetRawType() =>
        Bindings.BSScriptStructTypeInfo.GetRawType(Handle);
}
