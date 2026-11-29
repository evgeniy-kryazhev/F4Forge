namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::NEW_REFR_DATA</c>.</summary>
public sealed class NEWREFRDATA : CommonLibObject
{
    internal NEWREFRDATA(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NEWREFRDATA? FromHandle(nint address) => address == 0 ? null : new NEWREFRDATA(address);

    /// <summary><c>RE::NEW_REFR_DATA::HandlePre3D(RE::TESObjectREFR*)</c></summary>
    public void HandlePre3D(TESObjectREFR? arg0) =>
        Bindings.NEWREFRDATA.HandlePre3D(Handle, arg0?.Handle ?? 0);

    /// <summary><c>RE::NEW_REFR_DATA::NEW_REFR_DATA()</c></summary>
    public static OwnedValue<NEWREFRDATA> Create()
    {
        var result = Bindings.NEWREFRDATA.Create();
        return OwnedValue<NEWREFRDATA>.Create(result, static address => new NEWREFRDATA(address));
    }
}
