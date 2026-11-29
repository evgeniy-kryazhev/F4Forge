namespace F4Forge.Handles;

using F4Forge.Bridge;
using F4Forge.Combat;
using F4Forge.CommonLib;

/// <summary>Operations on <c>RE::BSPointerHandleManagerInterface&lt;RE::Projectile, RE::HandleManager&gt;</c>.</summary>
public static class BSPointerHandleManagerInterfaceOfREProjectileAndREHandleManager
{
    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::Projectile, RE::HandleManager&gt;::CreateHandle(RE::Projectile*)</c></summary>
    public static OwnedValue<ProjectileHandle> CreateHandle(Projectile? ptr)
    {
        var result = Bindings.BSPointerHandleManagerInterfaceOfREProjectileAndREHandleManager.CreateHandle(ptr?.Handle ?? 0);
        return OwnedValue<ProjectileHandle>.Create(result, static address => new ProjectileHandle(address));
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::Projectile, RE::HandleManager&gt;::GetHandle(RE::Projectile*)</c></summary>
    public static OwnedValue<ProjectileHandle> GetHandle(Projectile? ptr)
    {
        var result = Bindings.BSPointerHandleManagerInterfaceOfREProjectileAndREHandleManager.GetHandle(ptr?.Handle ?? 0);
        return OwnedValue<ProjectileHandle>.Create(result, static address => new ProjectileHandle(address));
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::Projectile, RE::HandleManager&gt;::GetSmartPointer(const RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;)</c></summary>
    public static NativeValue GetSmartPointer(ProjectileHandle @in)
    {
        ArgumentNullException.ThrowIfNull(@in);

        return Bindings.BSPointerHandleManagerInterfaceOfREProjectileAndREHandleManager.GetSmartPointerOverload5f22b46962582653(@in.Handle);
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::Projectile, RE::HandleManager&gt;::GetSmartPointer(const RE::BSPointerHandle&lt;RE::Projectile, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;, RE::NiPointer&lt;RE::Projectile&gt; &amp;)</c></summary>
    public static bool GetSmartPointer(ProjectileHandle @in, nint @out)
    {
        ArgumentNullException.ThrowIfNull(@in);

        return Bindings.BSPointerHandleManagerInterfaceOfREProjectileAndREHandleManager.GetSmartPointerOverloadea8e38205ccb5e3e(@in.Handle, @out);
    }
}
