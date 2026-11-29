namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Memory;

/// <summary>Typed view of <c>RE::BSShaderMaterial</c>.</summary>
public sealed class BSShaderMaterial : CommonLibObject
{
    internal BSShaderMaterial(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSShaderMaterial? FromHandle(nint address) => address == 0 ? null : new BSShaderMaterial(address);

    /// <summary>Views the same native address as its primary BSIntrusiveRefCounted base subobject.</summary>
    public BSIntrusiveRefCounted AsBSIntrusiveRefCounted() => ShareLifetime(new BSIntrusiveRefCounted(Handle));

    /// <summary><c>RE::BSShaderMaterial::ComputeCRC32(unsigned int, bool)</c></summary>
    public uint ComputeCRC32(uint uniqueID, bool combining) =>
        Bindings.BSShaderMaterial.ComputeCRC32(Handle, uniqueID, combining);

    /// <summary><c>RE::BSShaderMaterial::CopyMembers(const RE::BSShaderMaterial*)</c></summary>
    public void CopyMembers(BSShaderMaterial? other) =>
        Bindings.BSShaderMaterial.CopyMembers(Handle, other?.Handle ?? 0);

    /// <summary><c>RE::BSShaderMaterial::Create()</c></summary>
    public BSShaderMaterial? Create()
    {
        var result = Bindings.BSShaderMaterial.Create(Handle);
        return ShareLifetime(BSShaderMaterial.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderMaterial::DoIsCopy(const RE::BSShaderMaterial*)</c></summary>
    public bool DoIsCopy(BSShaderMaterial? other) =>
        Bindings.BSShaderMaterial.DoIsCopy(Handle, other?.Handle ?? 0);

    /// <summary><c>RE::BSShaderMaterial::GetDefault()</c></summary>
    public BSShaderMaterial? GetDefault()
    {
        var result = Bindings.BSShaderMaterial.GetDefault(Handle);
        return ShareLifetime(BSShaderMaterial.FromHandle(result));
    }

    /// <summary><c>RE::BSShaderMaterial::GetFeature()</c></summary>
    public int GetFeature() =>
        Bindings.BSShaderMaterial.GetFeature(Handle);

    /// <summary><c>RE::BSShaderMaterial::GetType()</c></summary>
    public int GetNativeType() =>
        Bindings.BSShaderMaterial.GetType(Handle);

    /// <summary><c>RE::BSShaderMaterial::ReceiveValuesFromRootMaterial(RE::BSShaderProperty*)</c></summary>
    public void ReceiveValuesFromRootMaterial(BSShaderProperty? property) =>
        Bindings.BSShaderMaterial.ReceiveValuesFromRootMaterial(Handle, property?.Handle ?? 0);
}
