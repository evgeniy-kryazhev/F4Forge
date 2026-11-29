namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiRect&lt;std::int32_t&gt;</c>.</summary>
public sealed class NiRectOfStdInt32T : CommonLibObject
{
    internal NiRectOfStdInt32T(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiRectOfStdInt32T? FromHandle(nint address) => address == 0 ? null : new NiRectOfStdInt32T(address);

    /// <summary><c>RE::NiRect&lt;std::int32_t&gt;::NiRect(RE::NiRect&lt;std::int32_t&gt; &amp;&amp;)</c></summary>
    public static OwnedValue<NiRectOfStdInt32T> Create(nint arg0)
    {
        var result = Bindings.NiRectOfStdInt32T.CreateOverloada1ea634764292355(arg0);
        return OwnedValue<NiRectOfStdInt32T>.Create(result, static address => new NiRectOfStdInt32T(address));
    }

    /// <summary><c>RE::NiRect&lt;std::int32_t&gt;::NiRect(const RE::NiRect&lt;std::int32_t&gt; &amp;)</c></summary>
    public static OwnedValue<NiRectOfStdInt32T> Create(NiRectOfStdInt32T arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.NiRectOfStdInt32T.CreateOverload6a6af42bb037f32c(arg0.Handle);
        return OwnedValue<NiRectOfStdInt32T>.Create(result, static address => new NiRectOfStdInt32T(address));
    }

    /// <summary><c>RE::NiRect&lt;std::int32_t&gt;::NiRect(int, int, int, int)</c></summary>
    public static OwnedValue<NiRectOfStdInt32T> CreateOverloadc23cf47d6511505(int left, int right, int top, int bottom)
    {
        var result = Bindings.NiRectOfStdInt32T.CreateOverloadc23cf47d6511505(left, right, top, bottom);
        return OwnedValue<NiRectOfStdInt32T>.Create(result, static address => new NiRectOfStdInt32T(address));
    }
}
