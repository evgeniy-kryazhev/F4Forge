namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::ActionControl</c>.</summary>
public sealed class GFxActionControl : CommonLibObject
{
    internal GFxActionControl(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxActionControl? FromHandle(nint address) => address == 0 ? null : new GFxActionControl(address);

    /// <summary><c>Scaleform::GFx::ActionControl::ActionControl(REX::TEnumSet&lt;Scaleform::GFx::ActionControl::ActionControlFlags, unsigned int&gt;)</c></summary>
    public static OwnedValue<GFxActionControl> Create(nint actionFlags) =>
        OwnedValue<GFxActionControl>.Create(Bindings.Scaleform.GFxActionControl.Create(actionFlags), static address => new GFxActionControl(address));
}
