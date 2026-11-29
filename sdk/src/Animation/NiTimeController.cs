namespace F4Forge.Animation;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::NiTimeController</c>.</summary>
public sealed class NiTimeController : CommonLibObject
{
    internal NiTimeController(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static NiTimeController? FromHandle(nint address) => address == 0 ? null : new NiTimeController(address);

    /// <summary>Views the same native address as its primary NiObject base subobject.</summary>
    public NiObject AsNiObject() => ShareLifetime(new NiObject(Handle));

    /// <summary>Views the same native address as its primary NiRefObject base subobject.</summary>
    public NiRefObject AsNiRefObject() => ShareLifetime(new NiRefObject(Handle));

    /// <summary><c>RE::NiTimeController::ComputeScaledTime(float)</c></summary>
    public float ComputeScaledTime(float time) =>
        Bindings.NiTimeController.ComputeScaledTime(Handle, time);

    /// <summary><c>RE::NiTimeController::IsStreamable() const</c></summary>
    public bool IsStreamable() =>
        Bindings.NiTimeController.IsStreamable(Handle);

    /// <summary><c>RE::NiTimeController::IsTransformController() const</c></summary>
    public bool IsTransformController() =>
        Bindings.NiTimeController.IsTransformController(Handle);

    /// <summary><c>RE::NiTimeController::IsVertexController() const</c></summary>
    public bool IsVertexController() =>
        Bindings.NiTimeController.IsVertexController(Handle);

    /// <summary><c>RE::NiTimeController::OnPreDisplay()</c></summary>
    public void OnPreDisplay() =>
        Bindings.NiTimeController.OnPreDisplay(Handle);

    /// <summary><c>RE::NiTimeController::SetTarget(RE::NiObjectNET*)</c></summary>
    public void SetTarget(NiObjectNET? target) =>
        Bindings.NiTimeController.SetTarget(Handle, target?.Handle ?? 0);

    /// <summary><c>RE::NiTimeController::Start()</c></summary>
    public void Start() =>
        Bindings.NiTimeController.StartOverloada599753dee590be7(Handle);

    /// <summary><c>RE::NiTimeController::Start(float)</c></summary>
    public void Start(float time) =>
        Bindings.NiTimeController.StartOverload650a69404f3827dd(Handle, time);

    /// <summary><c>RE::NiTimeController::Stop()</c></summary>
    public void Stop() =>
        Bindings.NiTimeController.Stop(Handle);

    /// <summary><c>RE::NiTimeController::Update(RE::NiUpdateData&amp;)</c></summary>
    public void Update(nint updateData) =>
        Bindings.NiTimeController.Update(Handle, updateData);
}
