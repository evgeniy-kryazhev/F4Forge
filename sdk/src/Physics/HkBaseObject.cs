namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkBaseObject</c>.</summary>
public sealed class HkBaseObject : CommonLibObject
{
    internal HkBaseObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkBaseObject? FromHandle(nint address) => address == 0 ? null : new HkBaseObject(address);

    /// <summary><c>RE::hkBaseObject::__first_virtual_table_function__()</c></summary>
    public void FirstVirtualTableFunction() =>
        Bindings.HkBaseObject.FirstVirtualTableFunction(Handle);

    /// <summary><c>RE::hkBaseObject::hkBaseObject()</c></summary>
    public static OwnedValue<HkBaseObject> Create()
    {
        var result = Bindings.HkBaseObject.Create();
        return OwnedValue<HkBaseObject>.Create(result, static address => new HkBaseObject(address));
    }
}
