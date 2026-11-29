namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiRect&lt;std::uint32_t&gt;</c>.</summary>
public sealed class NiRectOfStdUint32T : CommonLibObject
{
    internal NiRectOfStdUint32T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiRectOfStdUint32T? FromHandle(nint address) => address == 0 ? null : new NiRectOfStdUint32T(address);

    /// <summary><c>RE::NiRect&lt;std::uint32_t&gt;::NiRect(RE::NiRect&lt;std::uint32_t&gt; &amp;&amp;)</c></summary>
    public static OwnedValue<NiRectOfStdUint32T> Create(nint arg0)
    {
        var result = Bindings.NiRectOfStdUint32T.CreateOverloade081d711bcdfd367(arg0);
        return OwnedValue<NiRectOfStdUint32T>.Create(result, static address => new NiRectOfStdUint32T(address));
    }

    /// <summary><c>RE::NiRect&lt;std::uint32_t&gt;::NiRect(const RE::NiRect&lt;std::uint32_t&gt; &amp;)</c></summary>
    public static OwnedValue<NiRectOfStdUint32T> Create(NiRectOfStdUint32T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.NiRectOfStdUint32T.CreateOverload3b5363dfdca45e30(arg0.Handle);
        return OwnedValue<NiRectOfStdUint32T>.Create(result, static address => new NiRectOfStdUint32T(address));
    }

    /// <summary><c>RE::NiRect&lt;std::uint32_t&gt;::NiRect(unsigned int, unsigned int, unsigned int, unsigned int)</c></summary>
    public static OwnedValue<NiRectOfStdUint32T> Create(uint left, uint right, uint top, uint bottom)
    {
        var result = Bindings.NiRectOfStdUint32T.CreateOverload9b6b985a204194b2(left, right, top, bottom);
        return OwnedValue<NiRectOfStdUint32T>.Create(result, static address => new NiRectOfStdUint32T(address));
    }
}
