namespace F4Forge.Audio;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSISoundDescriptor</c>.</summary>
public sealed class BSISoundDescriptor : CommonLibObject
{
    internal BSISoundDescriptor(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSISoundDescriptor? FromHandle(nint address) => address == 0 ? null : new BSISoundDescriptor(address);

    /// <summary><c>RE::BSISoundDescriptor::DoAudibilityTest(float) const</c></summary>
    public bool DoAudibilityTest(float distance) =>
        Bindings.BSISoundDescriptor.DoAudibilityTest(Handle, distance);

    /// <summary><c>RE::BSISoundDescriptor::DoGetMultiResolves() const</c></summary>
    public bool DoGetMultiResolves() =>
        Bindings.BSISoundDescriptor.DoGetMultiResolves(Handle);

    /// <summary><c>RE::BSISoundDescriptor::DoMultiResolve(RE::BSTArray&lt;RE::BSISoundDescriptor::Resolution, RE::BSScrapArrayAllocator&gt; &amp;, RE::BSISoundDescriptor::ExtraResolutionData *) const</c></summary>
    public bool DoMultiResolve(nint resolution, nint data) =>
        Bindings.BSISoundDescriptor.DoMultiResolve(Handle, resolution, data);

    /// <summary><c>RE::BSISoundDescriptor::DoResolve(RE::BSISoundDescriptor::Resolution &amp;, float, RE::BSISoundDescriptor::ExtraResolutionData *) const</c></summary>
    public bool DoResolve(nint resolution, float distance, nint data) =>
        Bindings.BSISoundDescriptor.DoResolve(Handle, resolution, distance, data);
}
