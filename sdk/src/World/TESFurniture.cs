namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Forms;
using F4Forge.Inventory;

/// <summary>Typed view of <c>RE::TESFurniture</c>.</summary>
public sealed class TESFurniture : CommonLibObject, IGameForm<TESFurniture>
{
    internal TESFurniture(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESFurniture? FromHandle(nint address) => address == 0 ? null : new TESFurniture(address);

    /// <summary>The native form record type used for typed game and mod lookup.</summary>
    public static int FormTypeId => 0x2A;

    /// <summary><c>RE::TESFurniture::GetContainer()</c></summary>
    public TESContainer? GetContainer()
    {
        var result = Bindings.TESFurniture.GetContainer(Handle);
        return ShareLifetime(TESContainer.FromHandle(result));
    }
}
