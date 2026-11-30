namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::ASConstString</c>.</summary>
public sealed class GFxASConstString : CommonLibObject
{
    internal GFxASConstString(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxASConstString? FromHandle(nint address) => address == 0 ? null : new GFxASConstString(address);

    /// <summary><c>Scaleform::GFx::ASConstString::ToCStr() const</c></summary>
    public nint ToCStr() =>
        Bindings.Scaleform.GFxASConstString.ToCStr(Handle);
}
