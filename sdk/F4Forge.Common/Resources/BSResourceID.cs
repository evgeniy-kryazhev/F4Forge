namespace F4Forge.Resources;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::BSResource::ID</c>.</summary>
public sealed class BSResourceID : CommonLibObject
{
    internal BSResourceID(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BSResourceID? FromHandle(nint address) => address == 0 ? null : new BSResourceID(address);

    /// <summary><c>RE::BSResource::ID::GenerateFromPath(const char *)</c></summary>
    public void GenerateFromPath(nint path) =>
        Bindings.BSResourceID.GenerateFromPath(Handle, path);

    /// <summary><c>RE::BSResource::ID::ID()</c></summary>
    public static OwnedValue<BSResourceID> CreateOverload29b1697cc8d5898()
    {
        var result = Bindings.BSResourceID.CreateOverload29b1697cc8d5898();
        return OwnedValue<BSResourceID>.Create(result, static address => new BSResourceID(address));
    }

    /// <summary><c>RE::BSResource::ID::ID(const RE::BSResource::ID &amp;)</c></summary>
    public static OwnedValue<BSResourceID> Create(BSResourceID arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        var result = Bindings.BSResourceID.CreateOverloadd83b3cefe4df8cf6(arg0.Handle);
        return OwnedValue<BSResourceID>.Create(result, static address => new BSResourceID(address));
    }

    /// <summary><c>RE::BSResource::ID::ID(const char *)</c></summary>
    public static OwnedValue<BSResourceID> CreateOverload90abaa93aa7b839(nint path)
    {
        var result = Bindings.BSResourceID.CreateOverloadcc6638ebca835ba1(path);
        return OwnedValue<BSResourceID>.Create(result, static address => new BSResourceID(address));
    }

    /// <summary><c>RE::BSResource::ID::operator==(const RE::BSResource::ID &amp;) const</c></summary>
    public bool OperatorEqual(BSResourceID arg0)
    {
        ArgumentNullException.ThrowIfNull(arg0);

        return Bindings.BSResourceID.OperatorEqual(Handle, arg0.Handle);
    }
}
