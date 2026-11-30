namespace F4Forge.Inventory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSInventoryInterface</c>.</summary>
public sealed class BGSInventoryInterface : CommonLibObject
{
    internal BGSInventoryInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSInventoryInterface? FromHandle(nint address) => address == 0 ? null : new BGSInventoryInterface(address);

    /// <summary><c>RE::BGSInventoryInterface::ForceMergeStacks(const unsigned int &amp;)</c></summary>
    public unsafe bool ForceMergeStacks(in uint handleID)
    {
        fixed (uint* handleIDPointer = &handleID)
        {
            return Bindings.BGSInventoryInterface.ForceMergeStacks(Handle, (nint)handleIDPointer);
        }
    }

    /// <summary><c>RE::BGSInventoryInterface::GetSingleton()</c></summary>
    public static BGSInventoryInterface? GetSingleton()
    {
        var result = Bindings.BGSInventoryInterface.GetSingleton();
        return BGSInventoryInterface.FromHandle(result);
    }

    /// <summary><c>RE::BGSInventoryInterface::RequestInventoryItem(const unsigned int &amp;) const</c></summary>
    public unsafe BGSInventoryItem? RequestInventoryItem(in uint handleID)
    {
        fixed (uint* handleIDPointer = &handleID)
        {
            var result = Bindings.BGSInventoryInterface.RequestInventoryItem(Handle, (nint)handleIDPointer);
            return ShareLifetime(BGSInventoryItem.FromHandle(result));
        }
    }
}
