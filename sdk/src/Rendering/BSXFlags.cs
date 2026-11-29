namespace F4Forge.Rendering;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSXFlags</c>.</summary>
public sealed class BSXFlags : CommonLibObject
{
    internal BSXFlags(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSXFlags? FromHandle(nint address) => address == 0 ? null : new BSXFlags(address);

    /// <summary><c>RE::BSXFlags::BSXFlags()</c></summary>
    public static OwnedValue<BSXFlags> Create()
    {
        var result = Bindings.BSXFlags.CreateOverload61934204854fd873();
        return OwnedValue<BSXFlags>.Create(result, static address => new BSXFlags(address));
    }

    /// <summary><c>RE::BSXFlags::BSXFlags(const REX::TEnumSet&lt;RE::BSXFlags::Flag, int&gt;)</c></summary>
    public static OwnedValue<BSXFlags> Create(nint @value)
    {
        var result = Bindings.BSXFlags.CreateOverload8891387a191947ee(@value);
        return OwnedValue<BSXFlags>.Create(result, static address => new BSXFlags(address));
    }

    /// <summary><c>RE::BSXFlags::Find(RE::NiObjectNET*)</c></summary>
    public static BSXFlags? Find(NiObjectNET? @object)
    {
        var result = Bindings.BSXFlags.Find(@object?.Handle ?? 0);
        return BSXFlags.FromHandle(result);
    }

    /// <summary><c>RE::BSXFlags::GetFlags() const</c></summary>
    public NativeValue GetFlags() =>
        Bindings.BSXFlags.GetFlags(Handle);

    /// <summary><c>RE::BSXFlags::SetFlags(const REX::TEnumSet&lt;RE::BSXFlags::Flag, int&gt;)</c></summary>
    public void SetFlags(nint @value) =>
        Bindings.BSXFlags.SetFlags(Handle, @value);
}
