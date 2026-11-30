namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScaleformTranslator</c>.</summary>
public sealed class BSScaleformTranslator : CommonLibObject
{
    internal BSScaleformTranslator(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScaleformTranslator? FromHandle(nint address) => address == 0 ? null : new BSScaleformTranslator(address);

    /// <summary><c>RE::BSScaleformTranslator::AddTranslations(RE::BSStreamParser&lt;wchar_t&gt; *)</c></summary>
    public void AddTranslations(nint parser) =>
        Bindings.BSScaleformTranslator.AddTranslations(Handle, parser);

    /// <summary><c>RE::BSScaleformTranslator::AddTranslationsFile(const char *)</c></summary>
    public void AddTranslationsFile(nint file) =>
        Bindings.BSScaleformTranslator.AddTranslationsFile(Handle, file);

    /// <summary><c>RE::BSScaleformTranslator::AddTranslationsMod(const char *)</c></summary>
    public void AddTranslationsMod(nint name) =>
        Bindings.BSScaleformTranslator.AddTranslationsMod(Handle, name);
}
