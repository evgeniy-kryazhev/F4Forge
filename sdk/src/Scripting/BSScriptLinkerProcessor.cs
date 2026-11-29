namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::LinkerProcessor</c>.</summary>
public sealed class BSScriptLinkerProcessor : CommonLibObject
{
    internal BSScriptLinkerProcessor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptLinkerProcessor? FromHandle(nint address) => address == 0 ? null : new BSScriptLinkerProcessor(address);

    /// <summary><c>RE::BSScript::LinkerProcessor::Clone()</c></summary>
    public BSScriptIObjectProcessor? Clone()
    {
        var result = Bindings.BSScriptLinkerProcessor.Clone(Handle);
        return ShareLifetime(BSScriptIObjectProcessor.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::LinkerProcessor::Process(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public bool Process(DetailBSFixedStringOfCharAndFalse className)
    {
        ArgumentNullException.ThrowIfNull(className);

        return Bindings.BSScriptLinkerProcessor.Process(Handle, className.Handle);
    }

    /// <summary><c>RE::BSScript::LinkerProcessor::SetLoader(RE::BSScript::ILoader *)</c></summary>
    public void SetLoader(BSScriptILoader? loader) =>
        Bindings.BSScriptLinkerProcessor.SetLoader(Handle, loader?.Handle ?? 0);
}
