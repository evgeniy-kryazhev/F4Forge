namespace F4Forge.Handles;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.World;

/// <summary>Operations on <c>RE::BSPointerHandleManagerInterface&lt;RE::TESObjectREFR, RE::HandleManager&gt;</c>.</summary>
public static class BSPointerHandleManagerInterfaceOfRETESObjectREFRAndREHandleManager
{
    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::TESObjectREFR, RE::HandleManager&gt;::CreateHandle(RE::TESObjectREFR*)</c></summary>
    public static OwnedValue<WorldReferenceHandle> CreateHandle(TESObjectREFR? ptr)
    {
        var result = Bindings.BSPointerHandleManagerInterfaceOfRETESObjectREFRAndREHandleManager.CreateHandle(ptr?.Handle ?? 0);
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::TESObjectREFR, RE::HandleManager&gt;::GetHandle(RE::TESObjectREFR*)</c></summary>
    public static OwnedValue<WorldReferenceHandle> GetHandle(TESObjectREFR? ptr)
    {
        var result = Bindings.BSPointerHandleManagerInterfaceOfRETESObjectREFRAndREHandleManager.GetHandle(ptr?.Handle ?? 0);
        return OwnedValue<WorldReferenceHandle>.Create(result, static address => new WorldReferenceHandle(address));
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::TESObjectREFR, RE::HandleManager&gt;::GetSmartPointer(const RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;)</c></summary>
    public static NativeValue GetSmartPointer(WorldReferenceHandle @in)
    {
        ArgumentNullException.ThrowIfNull(@in);

        return Bindings.BSPointerHandleManagerInterfaceOfRETESObjectREFRAndREHandleManager.GetSmartPointerOverloadf7b4083539026929(@in.Handle);
    }

    /// <summary><c>RE::BSPointerHandleManagerInterface&lt;RE::TESObjectREFR, RE::HandleManager&gt;::GetSmartPointer(const RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt; &amp;, RE::NiPointer&lt;RE::TESObjectREFR&gt; &amp;)</c></summary>
    public static bool GetSmartPointer(WorldReferenceHandle @in, nint @out)
    {
        ArgumentNullException.ThrowIfNull(@in);

        return Bindings.BSPointerHandleManagerInterfaceOfRETESObjectREFRAndREHandleManager.GetSmartPointerOverload4215fd4752ed765d(@in.Handle, @out);
    }
}
