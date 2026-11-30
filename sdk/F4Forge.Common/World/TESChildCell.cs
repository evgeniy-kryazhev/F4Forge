namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESChildCell</c>.</summary>
public sealed class TESChildCell : CommonLibObject
{
    internal TESChildCell(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESChildCell? FromHandle(nint address) => address == 0 ? null : new TESChildCell(address);

    /// <summary><c>RE::TESChildCell::GetSaveParentCell() const</c></summary>
    public TESObjectCELL? GetSaveParentCell()
    {
        var result = Bindings.TESChildCell.GetSaveParentCell(Handle);
        return ShareLifetime(TESObjectCELL.FromHandle(result));
    }
}
