namespace F4Forge.Handles;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Operations on <c>RE::BSPointerHandleManagerInterface&lt;RE::Actor, RE::HandleManager&gt;</c>.</summary>
public static class BSPointerHandleManagerInterfaceOfREActorAndREHandleManager
{
    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::Actor, RE::HandleManager&gt;::CreateHandle(RE::Actor*)</c></summary>
    public static OwnedValue<ActorHandle> CreateHandle(Actor? ptr)
    {
        var result = Bindings.BSPointerHandleManagerInterfaceOfREActorAndREHandleManager.CreateHandle(ptr?.Handle ?? 0);
        return OwnedValue<ActorHandle>.Create(result, static address => new ActorHandle(address));
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::Actor, RE::HandleManager&gt;::GetHandle(RE::Actor*)</c></summary>
    public static OwnedValue<ActorHandle> GetHandle(Actor? ptr)
    {
        var result = Bindings.BSPointerHandleManagerInterfaceOfREActorAndREHandleManager.GetHandle(ptr?.Handle ?? 0);
        return OwnedValue<ActorHandle>.Create(result, static address => new ActorHandle(address));
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::Actor, RE::HandleManager&gt;::GetSmartPointer(const RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;)</c></summary>
    public static NativeValue GetSmartPointer(ActorHandle @in)
    {
        ArgumentNullException.ThrowIfNull(@in);

        return Bindings.BSPointerHandleManagerInterfaceOfREActorAndREHandleManager.GetSmartPointerOverloadee82dadcbe3d843b(@in.Handle);
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::Actor, RE::HandleManager&gt;::GetSmartPointer(const RE::BSPointerHandle&lt;RE::Actor, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;, RE::NiPointer&lt;RE::Actor&gt; &amp;)</c></summary>
    public static bool GetSmartPointer(ActorHandle @in, nint @out)
    {
        ArgumentNullException.ThrowIfNull(@in);

        return Bindings.BSPointerHandleManagerInterfaceOfREActorAndREHandleManager.GetSmartPointerOverload5165874e56ae62d0(@in.Handle, @out);
    }
}
