namespace F4Forge.F4SE.Tasks;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Borrowed view of <c>F4SE::TaskInterface</c>.</summary>
public sealed class TaskInterface : CommonLibObject
{
    internal TaskInterface(nint address) : base(address) { }

    /// <summary>Wraps the borrowed address of this exact native type. Zero returns null.</summary>
    public static TaskInterface? FromHandle(nint address) => address == 0 ? null : new TaskInterface(address);

    /// <summary><c>F4SE::GetTaskInterface()</c></summary>
    public static TaskInterface? GetInterface() =>
        TaskInterface.FromHandle(Bindings.F4SE.GlobalFunctions.GetTaskInterface());

    /// <summary><c>F4SE::TaskInterface::AddTask(F4SE::ITaskDelegate *) const</c></summary>
    public void AddTask(ITaskDelegate? task) =>
        Bindings.F4SE.TaskInterface.AddTaskOverload910ac94e49459548(Handle, task?.Handle ?? 0);

    /// <summary><c>F4SE::TaskInterface::AddTask(std::function&lt;void ()&gt;) const</c></summary>
    public void AddTask(nint task) =>
        Bindings.F4SE.TaskInterface.AddTaskOverloadbf668077c1b0902b(Handle, task);

    /// <summary><c>F4SE::TaskInterface::AddTaskPermanent(F4SE::ITaskDelegate *) const</c></summary>
    public void AddTaskPermanent(ITaskDelegate? task) =>
        Bindings.F4SE.TaskInterface.AddTaskPermanentOverload9fe639a880f2ee8(Handle, task?.Handle ?? 0);

    /// <summary><c>F4SE::TaskInterface::AddTaskPermanent(std::function&lt;void ()&gt;) const</c></summary>
    public void AddTaskPermanent(nint task) =>
        Bindings.F4SE.TaskInterface.AddTaskPermanentOverload491848cd2d9d0cb(Handle, task);

    /// <summary><c>F4SE::TaskInterface::AddUITask(F4SE::ITaskDelegate *) const</c></summary>
    public void AddUITask(ITaskDelegate? task) =>
        Bindings.F4SE.TaskInterface.AddUITaskOverload5e4152c25fb2c4ce(Handle, task?.Handle ?? 0);

    /// <summary><c>F4SE::TaskInterface::AddUITask(std::function&lt;void ()&gt;) const</c></summary>
    public void AddUITask(nint task) =>
        Bindings.F4SE.TaskInterface.AddUITaskOverload378da18170238501(Handle, task);

    /// <summary><c>F4SE::TaskInterface::Version() const</c></summary>
    public uint Version() =>
        Bindings.F4SE.TaskInterface.Version(Handle);
}
