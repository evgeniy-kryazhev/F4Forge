namespace F4Forge.Scaleform.Movies;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::Translator</c>.</summary>
public sealed class GFxTranslator : CommonLibObject
{
    internal GFxTranslator(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxTranslator? FromHandle(nint address) => address == 0 ? null : new GFxTranslator(address);

    /// <summary><c>Scaleform::GFx::Translator::Translator()</c></summary>
    public static OwnedValue<GFxTranslator> Create() =>
        OwnedValue<GFxTranslator>.Create(Bindings.Scaleform.GFxTranslator.CreateOverload3388cc24f95a04cd(), static address => new GFxTranslator(address));

    /// <summary><c>Scaleform::GFx::Translator::Translator(REX::TEnumSet&lt;Scaleform::GFx::Translator::WordWrappingType, unsigned int&gt;)</c></summary>
    public static OwnedValue<GFxTranslator> Create(nint wwMode) =>
        OwnedValue<GFxTranslator>.Create(Bindings.Scaleform.GFxTranslator.CreateOverloadee4cb296fdecb620(wwMode), static address => new GFxTranslator(address));
}
