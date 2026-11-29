namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::IObjectProcessor</c>.</summary>
public sealed class BSScriptIObjectProcessor : CommonLibObject
{
    internal BSScriptIObjectProcessor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptIObjectProcessor? FromHandle(nint address) => address == 0 ? null : new BSScriptIObjectProcessor(address);

    /// <summary><c>RE::BSScript::IObjectProcessor::Clone()</c></summary>
    public BSScriptIObjectProcessor? Clone()
    {
        var result = Bindings.BSScriptIObjectProcessor.Clone(Handle);
        return ShareLifetime(BSScriptIObjectProcessor.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::IObjectProcessor::Process(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool Process(DetailBSFixedStringOfCharAndFalse className)
    {
        ArgumentNullException.ThrowIfNull(className);

        return Bindings.BSScriptIObjectProcessor.Process(Handle, className.Handle);
    }

    /// <summary><c>RE::BSScript::IObjectProcessor::SetLoader(RE::BSScript::ILoader *)</c></summary>
    public void SetLoader(BSScriptILoader? loader) =>
        Bindings.BSScriptIObjectProcessor.SetLoader(Handle, loader?.Handle ?? 0);
}
