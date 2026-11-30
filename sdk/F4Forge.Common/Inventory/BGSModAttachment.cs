namespace F4Forge.Inventory;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::BGSMod::Attachment</c>.</summary>
public static class BGSModAttachment
{
    /// <summary><c>RE::BGSMod::Attachment::GetAllLooseMods()</c></summary>
    public static nint GetAllLooseMods() =>
        Bindings.BGSModAttachment.GetAllLooseMods();
}
