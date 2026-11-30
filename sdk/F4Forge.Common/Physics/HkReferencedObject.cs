namespace F4Forge.Physics;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::hkReferencedObject</c>.</summary>
public sealed class HkReferencedObject : CommonLibObject
{
    internal HkReferencedObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static HkReferencedObject? FromHandle(nint address) => address == 0 ? null : new HkReferencedObject(address);

    /// <summary><c>RE::hkReferencedObject::AddReference()</c></summary>
    public void AddReference() =>
        Bindings.HkReferencedObject.AddReference(Handle);

    /// <summary><c>RE::hkReferencedObject::DeleteThisReferencedObject() const</c></summary>
    public void DeleteThisReferencedObject() =>
        Bindings.HkReferencedObject.DeleteThisReferencedObject(Handle);

    /// <summary><c>RE::hkReferencedObject::GetClassType() const</c></summary>
    public nint GetClassType() =>
        Bindings.HkReferencedObject.GetClassType(Handle);

    /// <summary><c>RE::hkReferencedObject::RemoveReference()</c></summary>
    public void RemoveReference() =>
        Bindings.HkReferencedObject.RemoveReference(Handle);

    /// <summary><c>RE::hkReferencedObject::hkReferencedObject()</c></summary>
    public static OwnedValue<HkReferencedObject> Create()
    {
        var result = Bindings.HkReferencedObject.Create();
        return OwnedValue<HkReferencedObject>.Create(result, static address => new HkReferencedObject(address));
    }
}
