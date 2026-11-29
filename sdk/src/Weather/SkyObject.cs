namespace F4Forge.Weather;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::SkyObject</c>.</summary>
public sealed class SkyObject : CommonLibObject
{
    internal SkyObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static SkyObject? FromHandle(nint address) => address == 0 ? null : new SkyObject(address);

    /// <summary><c>RE::SkyObject::GetRoot()</c></summary>
    public NiNode? GetRoot()
    {
        var result = Bindings.SkyObject.GetRoot(Handle);
        return ShareLifetime(NiNode.FromHandle(result));
    }

    /// <summary><c>RE::SkyObject::Update(RE::Sky*, float)</c></summary>
    public void Update(Sky? formal, float unk) =>
        Bindings.SkyObject.Update(Handle, formal?.Handle ?? 0, unk);
}
