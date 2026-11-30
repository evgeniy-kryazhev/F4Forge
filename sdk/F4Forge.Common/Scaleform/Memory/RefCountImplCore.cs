namespace F4Forge.Scaleform.Memory;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>Scaleform::RefCountImplCore</c>.</summary>
public sealed class RefCountImplCore : CommonLibObject
{
    internal RefCountImplCore(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static RefCountImplCore? FromHandle(nint address) => address == 0 ? null : new RefCountImplCore(address);

    /// <summary><c>Scaleform::RefCountImplCore::RefCountImplCore()</c></summary>
    public static OwnedValue<RefCountImplCore> Create() =>
        OwnedValue<RefCountImplCore>.Create(Bindings.Scaleform.RefCountImplCore.Create(), static address => new RefCountImplCore(address));
}
