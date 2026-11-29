namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TESObject</c>.</summary>
public sealed class TESObject : CommonLibObject
{
    internal TESObject(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TESObject? FromHandle(nint address) => address == 0 ? null : new TESObject(address);

    /// <summary>Views the same native address as its primary TESForm base subobject.</summary>
    public TESForm AsTESForm() => ShareLifetime(new TESForm(Handle));

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::TESObject::Clone3D(RE::TESObjectREFR*, RE::NiPointer&lt;RE::NiAVObject&gt; &amp;, bool)</c></summary>
    public void Clone3D(TESObjectREFR? arg0, nint arg1, bool arg2) =>
        Bindings.TESObject.Clone3D(Handle, arg0?.Handle ?? 0, arg1, arg2);

    /// <summary><c>RE::TESObject::DecRef()</c></summary>
    public uint DecRef() =>
        Bindings.TESObject.DecRef(Handle);

    /// <summary><c>RE::TESObject::GetWaterType() const</c></summary>
    public TESWaterForm? GetWaterType()
    {
        var result = Bindings.TESObject.GetWaterType(Handle);
        return ShareLifetime(TESWaterForm.FromHandle(result));
    }

    /// <summary><c>RE::TESObject::IncRef()</c></summary>
    public uint IncRef() =>
        Bindings.TESObject.IncRef(Handle);

    /// <summary><c>RE::TESObject::IsAutoCalc() const</c></summary>
    public bool IsAutoCalc() =>
        Bindings.TESObject.IsAutoCalc(Handle);

    /// <summary><c>RE::TESObject::IsBoundAnimObject()</c></summary>
    public bool IsBoundAnimObject() =>
        Bindings.TESObject.IsBoundAnimObject(Handle);

    /// <summary><c>RE::TESObject::IsMarker()</c></summary>
    public bool IsMarker() =>
        Bindings.TESObject.IsMarker(Handle);

    /// <summary><c>RE::TESObject::IsOcclusionMarker()</c></summary>
    public bool IsOcclusionMarker() =>
        Bindings.TESObject.IsOcclusionMarker(Handle);

    /// <summary><c>RE::TESObject::LoadGraphics(RE::TESObjectREFR*)</c></summary>
    public NiAVObject? LoadGraphics(TESObjectREFR? @ref)
    {
        var result = Bindings.TESObject.LoadGraphics(Handle, @ref?.Handle ?? 0);
        return ShareLifetime(NiAVObject.FromHandle(result));
    }

    /// <summary><c>RE::TESObject::ReplaceModel()</c></summary>
    public bool ReplaceModel() =>
        Bindings.TESObject.ReplaceModel(Handle);

    /// <summary><c>RE::TESObject::SetAutoCalc(bool)</c></summary>
    public void SetAutoCalc(bool arg0) =>
        Bindings.TESObject.SetAutoCalc(Handle, arg0);

    /// <summary><c>RE::TESObject::UnClone3D(RE::TESObjectREFR*)</c></summary>
    public void UnClone3D(TESObjectREFR? requester) =>
        Bindings.TESObject.UnClone3D(Handle, requester?.Handle ?? 0);
}
