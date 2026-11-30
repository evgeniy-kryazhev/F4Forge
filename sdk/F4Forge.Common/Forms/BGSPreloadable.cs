namespace F4Forge.Forms;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Inventory;

/// <summary>Typed view of <c>RE::BGSPreloadable</c>.</summary>
public sealed class BGSPreloadable : CommonLibObject
{
    internal BGSPreloadable(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static BGSPreloadable? FromHandle(nint address) => address == 0 ? null : new BGSPreloadable(address);

    /// <summary>Views the same native address as its primary BaseFormComponent base subobject.</summary>
    public BaseFormComponent AsBaseFormComponent() => ShareLifetime(new BaseFormComponent(Handle));

    /// <summary><c>RE::BGSPreloadable::QueueModelsImpl(void *, RE::IO_TASK_PRIORITY, RE::QueuedFile*, const RE::TBO_InstanceData*)</c></summary>
    public void QueueModelsImpl(nint queued, int arg1, nint arg2, TBOInstanceData? arg3) =>
        Bindings.BGSPreloadable.QueueModelsImpl(Handle, queued, arg1, arg2, arg3?.Handle ?? 0);
}
