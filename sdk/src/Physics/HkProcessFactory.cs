namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkProcessFactory</c>.</summary>
public sealed class HkProcessFactory : CommonLibObject
{
    internal HkProcessFactory(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkProcessFactory? FromHandle(nint address) => address == 0 ? null : new HkProcessFactory(address);

    /// <summary><c>RE::hkProcessFactory::CreateProcess(const char *, RE::hkArray&lt;RE::hkProcessContext *, RE::hkContainerHeapAllocator&gt; &amp;)</c></summary>
    public HkProcess? CreateProcess(nint name, nint contexts)
    {
        var result = Bindings.HkProcessFactory.CreateProcess(Handle, name, contexts);
        return ShareLifetime(HkProcess.FromHandle(result));
    }

    /// <summary><c>RE::hkProcessFactory::GetSingleton()</c></summary>
    public static HkProcessFactory? GetSingleton()
    {
        var result = Bindings.HkProcessFactory.GetSingleton();
        return HkProcessFactory.FromHandle(result);
    }
}
