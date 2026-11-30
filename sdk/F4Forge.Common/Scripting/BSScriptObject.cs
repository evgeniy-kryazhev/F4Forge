namespace F4Forge.Scripting;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::BSScript::Object</c>.</summary>
public sealed class BSScriptObject : CommonLibObject
{
    internal BSScriptObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSScriptObject? FromHandle(nint address) => address == 0 ? null : new BSScriptObject(address);

    /// <summary><c>RE::BSScript::Object::DecRef() const</c></summary>
    public uint DecRef() =>
        Bindings.BSScriptObject.DecRef(Handle);

    /// <summary><c>RE::BSScript::Object::GetHandle() const</c></summary>
    public ulong GetHandle() =>
        Bindings.BSScriptObject.GetHandle(Handle);

    /// <summary><c>RE::BSScript::Object::GetProperty(const RE::detail::BSFixedString&lt;char, false&gt; &amp;)</c></summary>
    public BSScriptVariable? GetProperty(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.BSScriptObject.GetPropertyOverloadf0d1300e52446c7f(Handle, name.Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Object::GetProperty(const RE::detail::BSFixedString&lt;char, false&gt; &amp;) const</c></summary>
    public BSScriptVariable? GetPropertyReadOnly(DetailBSFixedStringOfCharAndFalse name)
    {
        ArgumentNullException.ThrowIfNull(name);

        var result = Bindings.BSScriptObject.GetPropertyOverload75ea56235d59cf6c(Handle, name.Handle);
        return ShareLifetime(BSScriptVariable.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Object::GetTypeInfo()</c></summary>
    public BSScriptObjectTypeInfo? GetTypeInfo()
    {
        var result = Bindings.BSScriptObject.GetTypeInfoOverload5126b6f0de09d90e(Handle);
        return ShareLifetime(BSScriptObjectTypeInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Object::GetTypeInfo() const</c></summary>
    public BSScriptObjectTypeInfo? GetTypeInfoReadOnly()
    {
        var result = Bindings.BSScriptObject.GetTypeInfoOverloadc936d8b734cc57a1(Handle);
        return ShareLifetime(BSScriptObjectTypeInfo.FromHandle(result));
    }

    /// <summary><c>RE::BSScript::Object::IncRef() const</c></summary>
    public void IncRef() =>
        Bindings.BSScriptObject.IncRef(Handle);

    /// <summary><c>RE::BSScript::Object::IsConstructed() const</c></summary>
    public bool IsConstructed() =>
        Bindings.BSScriptObject.IsConstructed(Handle);

    /// <summary><c>RE::BSScript::Object::IsInitialized() const</c></summary>
    public bool IsInitialized() =>
        Bindings.BSScriptObject.IsInitialized(Handle);

    /// <summary><c>RE::BSScript::Object::IsValid() const</c></summary>
    public bool IsValid() =>
        Bindings.BSScriptObject.IsValid(Handle);

    /// <summary><c>RE::BSScript::Object::Resolve(unsigned int) const</c></summary>
    public nint Resolve(uint typeID) =>
        Bindings.BSScriptObject.Resolve(Handle, typeID);
}
