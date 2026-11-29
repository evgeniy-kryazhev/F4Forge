namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSNumericIDIndex</c>.</summary>
public sealed class BGSNumericIDIndex : CommonLibObject
{
    internal BGSNumericIDIndex(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSNumericIDIndex? FromHandle(nint address) => address == 0 ? null : new BGSNumericIDIndex(address);

    /// <summary><c>RE::BGSNumericIDIndex::GetNumericID() const</c></summary>
    public uint GetNumericID() =>
        Bindings.BGSNumericIDIndex.GetNumericID(Handle);

    /// <summary><c>RE::BGSNumericIDIndex::IsCreated() const</c></summary>
    public bool IsCreated() =>
        Bindings.BGSNumericIDIndex.IsCreated(Handle);

    /// <summary><c>RE::BGSNumericIDIndex::IsDefault() const</c></summary>
    public bool IsDefault() =>
        Bindings.BGSNumericIDIndex.IsDefault(Handle);

    /// <summary><c>RE::BGSNumericIDIndex::SetNumericID(unsigned int)</c></summary>
    public void SetNumericID(uint formID) =>
        Bindings.BGSNumericIDIndex.SetNumericID(Handle, formID);
}
