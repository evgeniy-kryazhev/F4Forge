namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::WorkbenchMenuBase::InitParams</c>.</summary>
public sealed class WorkbenchMenuBaseInitParams : CommonLibObject
{
    internal WorkbenchMenuBaseInitParams(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static WorkbenchMenuBaseInitParams? FromHandle(nint address) => address == 0 ? null : new WorkbenchMenuBaseInitParams(address);

    /// <summary><c>RE::WorkbenchMenuBase::InitParams::InitParams()</c></summary>
    public static OwnedValue<WorkbenchMenuBaseInitParams> Create()
    {
        var result = Bindings.WorkbenchMenuBaseInitParams.Create();
        return OwnedValue<WorkbenchMenuBaseInitParams>.Create(result, static address => new WorkbenchMenuBaseInitParams(address));
    }
}
