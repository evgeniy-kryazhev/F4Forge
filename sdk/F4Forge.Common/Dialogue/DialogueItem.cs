namespace F4Forge.Dialogue;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::DialogueItem</c>.</summary>
public sealed class DialogueItem : CommonLibObject
{
    internal DialogueItem(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static DialogueItem? FromHandle(nint address) => address == 0 ? null : new DialogueItem(address);

    /// <summary><c>RE::DialogueItem::GetCurrentResponse()</c></summary>
    public nint GetCurrentResponse() =>
        Bindings.DialogueItem.GetCurrentResponse(Handle);
}
