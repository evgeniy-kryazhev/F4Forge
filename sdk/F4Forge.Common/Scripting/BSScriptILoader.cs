namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSScript::ILoader</c>.</summary>
public sealed class BSScriptILoader : CommonLibObject
{
    internal BSScriptILoader(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptILoader? FromHandle(nint address) => address == 0 ? null : new BSScriptILoader(address);

    /// <summary><c>RE::BSScript::ILoader::Clone() const</c></summary>
    public BSScriptILoader? Clone()
    {
        var result = Bindings.BSScriptILoader.Clone(Handle);
        return ShareLifetime(BSScriptILoader.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::ILoader::GetClass(const char *, RE::BSScript::UnlinkedTypes::Object &amp;)</c></summary>
    public bool GetClass(nint name, nint unlinkedClass) =>
        Bindings.BSScriptILoader.GetClass(Handle, name, unlinkedClass);

    /// <summary><c>RE::BSScript::ILoader::SetScriptStore(const RE::BSTSmartPointer&lt;RE::BSScript::IStore, RE::BSTSmartPointerIntrusiveRefCount&gt; &amp;)</c></summary>
    public void SetScriptStore(nint newStore) =>
        Bindings.BSScriptILoader.SetScriptStore(Handle, newStore);
}
