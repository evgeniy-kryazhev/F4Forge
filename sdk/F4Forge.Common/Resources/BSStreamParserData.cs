namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSStreamParserData</c>.</summary>
public sealed class BSStreamParserData : CommonLibObject
{
    internal BSStreamParserData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSStreamParserData? FromHandle(nint address) => address == 0 ? null : new BSStreamParserData(address);

    /// <summary><c>RE::BSStreamParserData::Begin()</c></summary>
    public bool Begin() =>
        Bindings.BSStreamParserData.Begin(Handle);

    /// <summary><c>RE::BSStreamParserData::End()</c></summary>
    public void End() =>
        Bindings.BSStreamParserData.End(Handle);

    /// <summary><c>RE::BSStreamParserData::GetStream()</c></summary>
    public NiBinaryStream? GetStream()
    {
        var result = Bindings.BSStreamParserData.GetStream(Handle);
        return ShareLifetime(NiBinaryStream.FromHandle(result));
    }
}
