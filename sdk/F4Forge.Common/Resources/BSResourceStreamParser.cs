namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResourceStreamParser</c>.</summary>
public sealed class BSResourceStreamParser : CommonLibObject
{
    internal BSResourceStreamParser(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceStreamParser? FromHandle(nint address) => address == 0 ? null : new BSResourceStreamParser(address);

    /// <summary><c>RE::BSResourceStreamParser::BSResourceStreamParser(const char *)</c></summary>
    public static OwnedValue<BSResourceStreamParser> Create(nint file)
    {
        var result = Bindings.BSResourceStreamParser.Create(file);
        return OwnedValue<BSResourceStreamParser>.Create(result, static address => new BSResourceStreamParser(address));
    }

    /// <summary><c>RE::BSResourceStreamParser::Begin()</c></summary>
    public bool Begin() =>
        Bindings.BSResourceStreamParser.Begin(Handle);

    /// <summary><c>RE::BSResourceStreamParser::End()</c></summary>
    public void End() =>
        Bindings.BSResourceStreamParser.End(Handle);

    /// <summary><c>RE::BSResourceStreamParser::GetStream()</c></summary>
    public NiBinaryStream? GetStream()
    {
        var result = Bindings.BSResourceStreamParser.GetStream(Handle);
        return ShareLifetime(NiBinaryStream.FromHandle(result));
    }
}
