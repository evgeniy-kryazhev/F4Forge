namespace F4Forge.Dialogue;

using F4Forge.Animation;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESResponse</c>.</summary>
public sealed class TESResponse : CommonLibObject
{
    internal TESResponse(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESResponse? FromHandle(nint address) => address == 0 ? null : new TESResponse(address);

    /// <summary><c>RE::TESResponse::GetResponseText()</c></summary>
    public nint GetResponseText() =>
        Bindings.TESResponse.GetResponseText(Handle);

    /// <summary><c>RE::TESResponse::GetSpeakerIdle()</c></summary>
    public TESIdleForm? GetSpeakerIdle()
    {
        var result = Bindings.TESResponse.GetSpeakerIdle(Handle);
        return ShareLifetime(TESIdleForm.FromHandle(result));
    }
}
