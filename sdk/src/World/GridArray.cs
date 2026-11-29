namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::GridArray</c>.</summary>
public sealed class GridArray : CommonLibObject
{
    internal GridArray(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static GridArray? FromHandle(nint address) => address == 0 ? null : new GridArray(address);

    /// <summary><c>RE::GridArray::ClearItem(unsigned int, unsigned int)</c></summary>
    public void ClearItem(uint x, uint y) =>
        Bindings.GridArray.ClearItem(Handle, x, y);

    /// <summary><c>RE::GridArray::Detach(unsigned int, unsigned int)</c></summary>
    public void Detach(uint x, uint y) =>
        Bindings.GridArray.Detach(Handle, x, y);

    /// <summary><c>RE::GridArray::DetachAll()</c></summary>
    public void DetachAll() =>
        Bindings.GridArray.DetachAll(Handle);

    /// <summary><c>RE::GridArray::KillAll()</c></summary>
    public void KillAll() =>
        Bindings.GridArray.KillAll(Handle);

    /// <summary><c>RE::GridArray::MoveItem(unsigned int, unsigned int, unsigned int, unsigned int)</c></summary>
    public void MoveItem(uint fromX, uint fromY, uint toX, uint toY) =>
        Bindings.GridArray.MoveItem(Handle, fromX, fromY, toX, toY);

    /// <summary><c>RE::GridArray::SetCenter(int, int)</c></summary>
    public bool SetCenter(int x, int y) =>
        Bindings.GridArray.SetCenter(Handle, x, y);

    /// <summary><c>RE::GridArray::Shift(int, int)</c></summary>
    public void Shift(int x, int y) =>
        Bindings.GridArray.Shift(Handle, x, y);

    /// <summary><c>RE::GridArray::SwapItem(unsigned int, unsigned int, unsigned int, unsigned int)</c></summary>
    public void SwapItem(uint fromX, uint fromY, uint toX, uint toY) =>
        Bindings.GridArray.SwapItem(Handle, fromX, fromY, toX, toY);
}
