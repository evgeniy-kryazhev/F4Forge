namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiRect&lt;float&gt;</c>.</summary>
public sealed class NiRectOfFloat : CommonLibObject
{
    internal NiRectOfFloat(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiRectOfFloat? FromHandle(nint address) => address == 0 ? null : new NiRectOfFloat(address);

    /// <summary><c>RE::NiRect&lt;float&gt;::NiRect(RE::NiRect&lt;float&gt; &amp;&amp;)</c></summary>
    public static OwnedValue<NiRectOfFloat> Create(nint arg0)
    {
        var result = Bindings.NiRectOfFloat.CreateOverloadb82913a7f3e51e8b(arg0);
        return OwnedValue<NiRectOfFloat>.Create(result, static address => new NiRectOfFloat(address));
    }

    /// <summary><c>RE::NiRect&lt;float&gt;::NiRect(const RE::NiRect&lt;float&gt; &amp;)</c></summary>
    public static OwnedValue<NiRectOfFloat> Create(NiRectOfFloat arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.NiRectOfFloat.CreateOverload8c0a2a685645f5d4(arg0.Handle);
        return OwnedValue<NiRectOfFloat>.Create(result, static address => new NiRectOfFloat(address));
    }

    /// <summary><c>RE::NiRect&lt;float&gt;::NiRect(float, float, float, float)</c></summary>
    public static OwnedValue<NiRectOfFloat> Create(float left, float right, float top, float bottom)
    {
        var result = Bindings.NiRectOfFloat.CreateOverloaded78b471e2eea955(left, right, top, bottom);
        return OwnedValue<NiRectOfFloat>.Create(result, static address => new NiRectOfFloat(address));
    }
}
