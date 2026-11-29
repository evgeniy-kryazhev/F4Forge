namespace F4Forge.Scaleform.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::GFx::ResourceKey::KeyInterface</c>.</summary>
public sealed class GFxResourceKeyKeyInterface : CommonLibObject
{
    internal GFxResourceKeyKeyInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static GFxResourceKeyKeyInterface? FromHandle(nint address) => address == 0 ? null : new GFxResourceKeyKeyInterface(address);

    /// <summary><c>Scaleform::GFx::ResourceKey::KeyInterface::AddRef(void *)</c></summary>
    public void AddRef(nint data) =>
        Bindings.Scaleform.GFxResourceKeyKeyInterface.AddRef(Handle, data);

    /// <summary><c>Scaleform::GFx::ResourceKey::KeyInterface::GetFileURL(void *) const</c></summary>
    public nint GetFileURL(nint arg0) =>
        Bindings.Scaleform.GFxResourceKeyKeyInterface.GetFileURL(Handle, arg0);

    /// <summary><c>Scaleform::GFx::ResourceKey::KeyInterface::GetHashCode(void *) const</c></summary>
    public ulong GetHashCode(nint data) =>
        Bindings.Scaleform.GFxResourceKeyKeyInterface.GetHashCode(Handle, data);

    /// <summary><c>Scaleform::GFx::ResourceKey::KeyInterface::GetKeyType(void *) const</c></summary>
    public NativeEnums.Scaleform__GFx__ResourceKey__KeyType GetKeyType(nint data) =>
        (NativeEnums.Scaleform__GFx__ResourceKey__KeyType)Bindings.Scaleform.GFxResourceKeyKeyInterface.GetKeyType(Handle, data);

    /// <summary><c>Scaleform::GFx::ResourceKey::KeyInterface::KeyEquals(void *, const Scaleform::GFx::ResourceKey &amp;)</c></summary>
    public bool KeyEquals(nint data, nint other) =>
        Bindings.Scaleform.GFxResourceKeyKeyInterface.KeyEquals(Handle, data, other);

    /// <summary><c>Scaleform::GFx::ResourceKey::KeyInterface::Release(void *)</c></summary>
    public void Release(nint data) =>
        Bindings.Scaleform.GFxResourceKeyKeyInterface.Release(Handle, data);
}
