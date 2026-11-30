namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BGSMessage</c>.</summary>
public sealed class BGSMessage : CommonLibObject, IGameForm<BGSMessage>
{
    internal BGSMessage(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSMessage? FromHandle(nint address) => address == 0 ? null : new BGSMessage(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x6C;

    /// <summary><c>RE::BGSMessage::AddButton(RE::MESSAGEBOX_BUTTON*)</c></summary>
    public void AddButton(nint btn) =>
        Bindings.BGSMessage.AddButton(Handle, btn);

    /// <summary><c>RE::BGSMessage::GetConvertedDescription(RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public uint GetConvertedDescription(DetailBSFixedStringOfCharAndFalse result)
    {
        ArgumentNullException.ThrowIfNull(result);

        return Bindings.BGSMessage.GetConvertedDescription(Handle, result.Handle);
    }
}
