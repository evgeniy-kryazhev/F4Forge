namespace F4Forge.Geometry;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NiColor</c>.</summary>
public sealed class NiColor : CommonLibObject
{
    internal NiColor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiColor? FromHandle(nint address) => address == 0 ? null : new NiColor(address);

    /// <summary><c>RE::NiColor::NiColor()</c></summary>
    public static OwnedValue<NiColor> Create()
    {
        var result = Bindings.NiColor.CreateOverload73789ca37c2acbf3();
        return OwnedValue<NiColor>.Create(result, static address => new NiColor(address));
    }

    /// <summary><c>RE::NiColor::NiColor(float, float, float)</c></summary>
    public static OwnedValue<NiColor> Create(float red, float green, float blue)
    {
        var result = Bindings.NiColor.CreateOverload783f44a962fd3b1a(red, green, blue);
        return OwnedValue<NiColor>.Create(result, static address => new NiColor(address));
    }
}
