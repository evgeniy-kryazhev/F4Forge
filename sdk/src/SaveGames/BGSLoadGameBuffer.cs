namespace F4Forge.SaveGames;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BGSLoadGameBuffer</c>.</summary>
public sealed class BGSLoadGameBuffer : CommonLibObject
{
    internal BGSLoadGameBuffer(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSLoadGameBuffer? FromHandle(nint address) => address == 0 ? null : new BGSLoadGameBuffer(address);

    /// <summary><c>RE::BGSLoadGameBuffer::GetVersion()</c></summary>
    public byte GetVersion() =>
        Bindings.BGSLoadGameBuffer.GetVersion(Handle);

    /// <summary><c>RE::BGSLoadGameBuffer::LoadDataEndian(void *, unsigned int, unsigned int)</c></summary>
    public void LoadDataEndian(nint data, uint offset, uint size) =>
        Bindings.BGSLoadGameBuffer.LoadDataEndian(Handle, data, offset, size);
}
