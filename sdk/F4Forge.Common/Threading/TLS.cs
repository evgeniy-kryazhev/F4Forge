namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::TLS</c>.</summary>
public sealed class TLS : CommonLibObject
{
    internal TLS(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TLS? FromHandle(nint address) => address == 0 ? null : new TLS(address);

    /// <summary><c>RE::TLS::GetSingleton()</c></summary>
    public static TLS? GetSingleton()
    {
        var result = Bindings.TLS.GetSingleton();
        return TLS.FromHandle(result);
    }
}
