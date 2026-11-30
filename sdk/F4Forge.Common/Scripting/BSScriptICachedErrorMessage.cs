namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::ICachedErrorMessage</c>.</summary>
public sealed class BSScriptICachedErrorMessage : CommonLibObject
{
    internal BSScriptICachedErrorMessage(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptICachedErrorMessage? FromHandle(nint address) => address == 0 ? null : new BSScriptICachedErrorMessage(address);

    /// <summary><c>RE::BSScript::ICachedErrorMessage::GetErrorMsg(RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public void GetErrorMsg(DetailBSFixedStringOfCharAndFalse message)
    {
        ArgumentNullException.ThrowIfNull(message);

        Bindings.BSScriptICachedErrorMessage.GetErrorMsg(Handle, message.Handle);
    }
}
