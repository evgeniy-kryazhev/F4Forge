namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::AS3::VM</c>.</summary>
public sealed class GFxAS3VM : CommonLibObject
{
    internal GFxAS3VM(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxAS3VM? FromHandle(nint address) => address == 0 ? null : new GFxAS3VM(address);

    /// <summary><c>Scaleform::GFx::AS3::VM::GetCurrCallFrame()</c></summary>
    public nint GetCurrCallFrame() =>
        Bindings.Scaleform.GFxAS3VM.GetCurrCallFrame(Handle);
}
