namespace F4Forge.UI;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSGFxObject</c>.</summary>
public sealed class BSGFxObject : CommonLibObject
{
    internal BSGFxObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSGFxObject? FromHandle(nint address) => address == 0 ? null : new BSGFxObject(address);

    /// <summary><c>RE::BSGFxObject::AcquireFlashObjectByMemberName(const Scaleform::GFx::Value &amp;, const char *)</c></summary>
    public nint AcquireFlashObjectByMemberName(nint flashObject, nint relativePathToMember) =>
        Bindings.BSGFxObject.AcquireFlashObjectByMemberName(Handle, flashObject, relativePathToMember);

    /// <summary><c>RE::BSGFxObject::AcquireFlashObjectByPath(const Scaleform::GFx::Movie &amp;, const char *)</c></summary>
    public nint AcquireFlashObjectByPath(nint parentMovie, nint absolutePathToMember) =>
        Bindings.BSGFxObject.AcquireFlashObjectByPath(Handle, parentMovie, absolutePathToMember);

    /// <summary><c>RE::BSGFxObject::BSGFxObject(const Scaleform::GFx::Movie &amp;, const char *)</c></summary>
    public static OwnedValue<BSGFxObject> CreateOverload7c26e385b7a15cdc(nint parentMovie, nint pathToObject)
    {
        var result = Bindings.BSGFxObject.CreateOverload7c26e385b7a15cdc(parentMovie, pathToObject);
        return OwnedValue<BSGFxObject>.Create(result, static address => new BSGFxObject(address));
    }

    /// <summary><c>RE::BSGFxObject::BSGFxObject(const Scaleform::GFx::Value &amp;)</c></summary>
    public static OwnedValue<BSGFxObject> Create(nint flashObject)
    {
        var result = Bindings.BSGFxObject.CreateOverloadef1878927906d46e(flashObject);
        return OwnedValue<BSGFxObject>.Create(result, static address => new BSGFxObject(address));
    }

    /// <summary><c>RE::BSGFxObject::BSGFxObject(const Scaleform::GFx::Value &amp;, const char *)</c></summary>
    public static OwnedValue<BSGFxObject> CreateOverload4eee2f84fcc6d0ef(nint flashObject, nint relativePathToMember)
    {
        var result = Bindings.BSGFxObject.CreateOverload4eee2f84fcc6d0ef(flashObject, relativePathToMember);
        return OwnedValue<BSGFxObject>.Create(result, static address => new BSGFxObject(address));
    }
}
