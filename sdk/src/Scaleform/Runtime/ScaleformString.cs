namespace F4Forge.Scaleform.Runtime;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::String</c>.</summary>
public sealed class ScaleformString : CommonLibObject
{
    internal ScaleformString(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static ScaleformString? FromHandle(nint address) => address == 0 ? null : new ScaleformString(address);

    /// <summary><c>Scaleform::String::c_str()</c></summary>
    public nint CStr() =>
        Bindings.Scaleform.String.CStr(Handle);

    /// <summary><c>Scaleform::String::empty()</c></summary>
    public bool Empty() =>
        Bindings.Scaleform.String.Empty(Handle);
}
