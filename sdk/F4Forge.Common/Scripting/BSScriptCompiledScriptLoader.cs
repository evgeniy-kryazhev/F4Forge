namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::CompiledScriptLoader</c>.</summary>
public sealed class BSScriptCompiledScriptLoader : CommonLibObject
{
    internal BSScriptCompiledScriptLoader(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptCompiledScriptLoader? FromHandle(nint address) => address == 0 ? null : new BSScriptCompiledScriptLoader(address);

    /// <summary><c>RE::BSScript::CompiledScriptLoader::Clone() const</c></summary>
    public BSScriptILoader? Clone()
    {
        var result = Bindings.BSScriptCompiledScriptLoader.Clone(Handle);
        return ShareLifetime(BSScriptILoader.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::CompiledScriptLoader::GetClass(const char *, RE::BSScript::UnlinkedTypes::Object &amp;)</c></summary>
    public bool GetClass(nint name, nint unlinkedClass) =>
        Bindings.BSScriptCompiledScriptLoader.GetClass(Handle, name, unlinkedClass);

    /// <summary><c>RE::BSScript::CompiledScriptLoader::SetScriptStore(const RE::BSTSmartPointer&lt;RE::BSScript::IStore, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void SetScriptStore(nint newStore) =>
        Bindings.BSScriptCompiledScriptLoader.SetScriptStore(Handle, newStore);
}
