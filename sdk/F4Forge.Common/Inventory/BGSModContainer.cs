namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSMod::Container</c>.</summary>
public sealed class BGSModContainer : CommonLibObject
{
    internal BGSModContainer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSModContainer? FromHandle(nint address) => address == 0 ? null : new BGSModContainer(address);

    /// <summary><c>RE::BGSMod::Container::GetData(RE::BGSMod::Container::Data *) const</c></summary>
    public nint GetData(nint data) =>
        Bindings.BGSModContainer.GetData(Handle, data);
}
