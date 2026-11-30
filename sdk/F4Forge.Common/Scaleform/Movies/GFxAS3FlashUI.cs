namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::AS3::FlashUI</c>.</summary>
public sealed class GFxAS3FlashUI : CommonLibObject
{
    internal GFxAS3FlashUI(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxAS3FlashUI? FromHandle(nint address) => address == 0 ? null : new GFxAS3FlashUI(address);

    /// <summary><c>Scaleform::GFx::AS3::FlashUI::OnOpCode(unsigned long long)</c></summary>
    public bool OnOpCode(ulong opCode) =>
        Bindings.Scaleform.GFxAS3FlashUI.OnOpCode(Handle, opCode);

    /// <summary><c>Scaleform::GFx::AS3::FlashUI::Output(Scaleform::GFx::AS3::FlashUI::OutputMessageType, const char *)</c></summary>
    public void Output(NativeEnums.Scaleform__GFx__AS3__FlashUI__OutputMessageType type, nint msg) =>
        Bindings.Scaleform.GFxAS3FlashUI.Output(Handle, (int)type, msg);
}
