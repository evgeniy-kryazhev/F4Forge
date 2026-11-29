namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::GridCellArray</c>.</summary>
public sealed class GridCellArray : CommonLibObject
{
    internal GridCellArray(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GridCellArray? FromHandle(nint address) => address == 0 ? null : new GridCellArray(address);

    /// <summary>Views the same native address as its primary GridArray base subobject.</summary>
    public GridArray AsGridArray() => ShareLifetime(new GridArray(Handle));

    /// <summary><c>RE::GridCellArray::ClearItem(unsigned int, unsigned int)</c></summary>
    public void ClearItem(uint x, uint y) =>
        Bindings.GridCellArray.ClearItem(Handle, x, y);

    /// <summary><c>RE::GridCellArray::Detach(unsigned int, unsigned int)</c></summary>
    public void Detach(uint x, uint y) =>
        Bindings.GridCellArray.Detach(Handle, x, y);

    /// <summary><c>RE::GridCellArray::Get(unsigned int, unsigned int) const</c></summary>
    public nint Get(uint x, uint y) =>
        Bindings.GridCellArray.Get(Handle, x, y);

    /// <summary><c>RE::GridCellArray::GetCell(unsigned int, unsigned int) const</c></summary>
    public TESObjectCELL? GetCell(uint x, uint y)
    {
        var result = Bindings.GridCellArray.GetCell(Handle, x, y);
        return ShareLifetime(TESObjectCELL.FromHandle(result));
    }

    /// <summary><c>RE::GridCellArray::KillAll()</c></summary>
    public void KillAll() =>
        Bindings.GridCellArray.KillAll(Handle);

    /// <summary><c>RE::GridCellArray::MoveItem(unsigned int, unsigned int, unsigned int, unsigned int)</c></summary>
    public void MoveItem(uint fromX, uint fromY, uint toX, uint toY) =>
        Bindings.GridCellArray.MoveItem(Handle, fromX, fromY, toX, toY);

    /// <summary><c>RE::GridCellArray::SetCenter(int, int)</c></summary>
    public bool SetCenter(int x, int y) =>
        Bindings.GridCellArray.SetCenter(Handle, x, y);

    /// <summary><c>RE::GridCellArray::SwapItem(unsigned int, unsigned int, unsigned int, unsigned int)</c></summary>
    public void SwapItem(uint fromX, uint fromY, uint toX, uint toY) =>
        Bindings.GridCellArray.SwapItem(Handle, fromX, fromY, toX, toY);
}
