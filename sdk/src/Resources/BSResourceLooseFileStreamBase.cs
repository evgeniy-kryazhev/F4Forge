namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::LooseFileStreamBase</c>.</summary>
public sealed class BSResourceLooseFileStreamBase : CommonLibObject
{
    internal BSResourceLooseFileStreamBase(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceLooseFileStreamBase? FromHandle(nint address) => address == 0 ? null : new BSResourceLooseFileStreamBase(address);

    /// <summary><c>RE::BSResource::LooseFileStreamBase::GetDirName() const</c></summary>
    public NativeValue GetDirName() =>
        Bindings.BSResourceLooseFileStreamBase.GetDirName(Handle);

    /// <summary><c>RE::BSResource::LooseFileStreamBase::GetFileName() const</c></summary>
    public NativeValue GetFileName() =>
        Bindings.BSResourceLooseFileStreamBase.GetFileName(Handle);

    /// <summary><c>RE::BSResource::LooseFileStreamBase::GetPrefix() const</c></summary>
    public NativeValue GetPrefix() =>
        Bindings.BSResourceLooseFileStreamBase.GetPrefix(Handle);
}
