namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGFxDisplayObject</c>.</summary>
public sealed class BSGFxDisplayObject : CommonLibObject
{
    internal BSGFxDisplayObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGFxDisplayObject? FromHandle(nint address) => address == 0 ? null : new BSGFxDisplayObject(address);

    /// <summary>Views the same native address as its primary BSGFxObject base subobject.</summary>
    public BSGFxObject AsBSGFxObject() => ShareLifetime(new BSGFxObject(Handle));

    /// <summary><c>RE::BSGFxDisplayObject::BSGFxDisplayObject(const Scaleform::GFx::Movie &amp;, const char *)</c></summary>
    public static OwnedValue<BSGFxDisplayObject> CreateOverloadd02611fd419fd3e(nint parentMovie, nint pathToObject)
    {
        var result = Bindings.BSGFxDisplayObject.CreateOverloadd02611fd419fd3e(parentMovie, pathToObject);
        return OwnedValue<BSGFxDisplayObject>.Create(result, static address => new BSGFxDisplayObject(address));
    }

    /// <summary><c>RE::BSGFxDisplayObject::BSGFxDisplayObject(const Scaleform::GFx::Value &amp;)</c></summary>
    public static OwnedValue<BSGFxDisplayObject> Create(nint flashObject)
    {
        var result = Bindings.BSGFxDisplayObject.CreateOverloade3b003f960a1c198(flashObject);
        return OwnedValue<BSGFxDisplayObject>.Create(result, static address => new BSGFxDisplayObject(address));
    }

    /// <summary><c>RE::BSGFxDisplayObject::BSGFxDisplayObject(const Scaleform::GFx::Value &amp;, const char *)</c></summary>
    public static OwnedValue<BSGFxDisplayObject> Create(nint flashObject, nint relativePathToMember)
    {
        var result = Bindings.BSGFxDisplayObject.CreateOverload91be0577d8c2b00d(flashObject, relativePathToMember);
        return OwnedValue<BSGFxDisplayObject>.Create(result, static address => new BSGFxDisplayObject(address));
    }

    /// <summary><c>RE::BSGFxDisplayObject::RemoveChild(const RE::BSGFxDisplayObject&amp;) const</c></summary>
    public void RemoveChild(BSGFxDisplayObject child)
    {
        ArgumentNullException.ThrowIfNull(child);

        Bindings.BSGFxDisplayObject.RemoveChild(Handle, child.Handle);
    }
}
