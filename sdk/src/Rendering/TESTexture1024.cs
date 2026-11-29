namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TESTexture1024</c>.</summary>
public sealed class TESTexture1024 : CommonLibObject
{
    internal TESTexture1024(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESTexture1024? FromHandle(nint address) => address == 0 ? null : new TESTexture1024(address);

    /// <summary><c>RE::TESTexture1024::GetMaxAllowedSize()</c></summary>
    public uint GetMaxAllowedSize() =>
        Bindings.TESTexture1024.GetMaxAllowedSize(Handle);
}
