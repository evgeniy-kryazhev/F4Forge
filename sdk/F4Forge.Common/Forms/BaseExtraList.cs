namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BaseExtraList</c>.</summary>
public sealed class BaseExtraList : CommonLibObject
{
    internal BaseExtraList(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BaseExtraList? FromHandle(nint address) => address == 0 ? null : new BaseExtraList(address);

    /// <summary><c>RE::BaseExtraList::AddExtra(RE::BSExtraData*)</c></summary>
    public void AddExtra(BSExtraData? extra) =>
        Bindings.BaseExtraList.AddExtra(Handle, extra?.Handle ?? 0);

    /// <summary><c>RE::BaseExtraList::GetByType(RE::EXTRA_DATA_TYPE) const</c></summary>
    public BSExtraData? GetByType(int type)
    {
        var result = Bindings.BaseExtraList.GetByType(Handle, type);
        return ShareLifetime(BSExtraData.FromHandle(result));
    }

    /// <summary><c>RE::BaseExtraList::HasType(RE::EXTRA_DATA_TYPE) const</c></summary>
    public bool HasType(int type) =>
        Bindings.BaseExtraList.HasType(Handle, type);

    /// <summary><c>RE::BaseExtraList::RemoveExtra(RE::EXTRA_DATA_TYPE)</c></summary>
    public NativeValue RemoveExtra(int type) =>
        Bindings.BaseExtraList.RemoveExtra(Handle, type);
}
