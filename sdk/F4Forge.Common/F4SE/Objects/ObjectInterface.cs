namespace F4Forge.F4SE.Objects;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::ObjectInterface</c>.</summary>
public sealed class ObjectInterface : CommonLibObject
{
    internal ObjectInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static ObjectInterface? FromHandle(nint address) => address == 0 ? null : new ObjectInterface(address);

    /// <summary><c>F4SE::GetObjectInterface()</c></summary>
    public static ObjectInterface? GetInterface() =>
        ObjectInterface.FromHandle(Bindings.F4SE.GlobalFunctions.GetObjectInterface());

    /// <summary><c>F4SE::ObjectInterface::GetDelayFunctorManager() const</c></summary>
    public nint GetDelayFunctorManager() =>
        Bindings.F4SE.ObjectInterface.GetDelayFunctorManager(Handle);

    /// <summary><c>F4SE::ObjectInterface::GetObjectRegistry() const</c></summary>
    public nint GetObjectRegistry() =>
        Bindings.F4SE.ObjectInterface.GetObjectRegistry(Handle);

    /// <summary><c>F4SE::ObjectInterface::GetPersistentObjectStorage() const</c></summary>
    public nint GetPersistentObjectStorage() =>
        Bindings.F4SE.ObjectInterface.GetPersistentObjectStorage(Handle);

    /// <summary><c>F4SE::ObjectInterface::Version() const</c></summary>
    public uint Version() =>
        Bindings.F4SE.ObjectInterface.Version(Handle);
}
