namespace F4Forge.Threading;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Inventory;
using F4Forge.Rendering;
using F4Forge.World;

/// <summary>Typed view of <c>RE::TaskQueueInterface</c>.</summary>
public sealed class TaskQueueInterface : CommonLibObject
{
    internal TaskQueueInterface(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TaskQueueInterface? FromHandle(nint address) => address == 0 ? null : new TaskQueueInterface(address);

    /// <summary><c>RE::TaskQueueInterface::GetSingleton()</c></summary>
    public static TaskQueueInterface? GetSingleton()
    {
        var result = Bindings.TaskQueueInterface.GetSingleton();
        return TaskQueueInterface.FromHandle(result);
    }

    /// <summary><c>RE::TaskQueueInterface::QueueClosePipboy()</c></summary>
    public void QueueClosePipboy() =>
        Bindings.TaskQueueInterface.QueueClosePipboy(Handle);

    /// <summary><c>RE::TaskQueueInterface::QueueRebuildBendableSpline(RE::TESObjectREFR&amp;, bool, RE::NiAVObject*)</c></summary>
    public void QueueRebuildBendableSpline(TESObjectREFR @ref, bool createPhysics, NiAVObject? childNode)
    {
        ArgumentNullException.ThrowIfNull(@ref);

        Bindings.TaskQueueInterface.QueueRebuildBendableSpline(Handle, @ref.Handle, createPhysics, childNode?.Handle ?? 0);
    }

    /// <summary><c>RE::TaskQueueInterface::QueueShow1stPerson(bool)</c></summary>
    public void QueueShow1stPerson(bool show1stPerson) =>
        Bindings.TaskQueueInterface.QueueShow1stPerson(Handle, show1stPerson);

    /// <summary><c>RE::TaskQueueInterface::QueueShowPipboy(RE::DEFAULT_OBJECT)</c></summary>
    public void QueueShowPipboy(int animType) =>
        Bindings.TaskQueueInterface.QueueShowPipboy(Handle, animType);

    /// <summary><c>RE::TaskQueueInterface::QueueUpdate3D(RE::TESObjectREFR*, unsigned int)</c></summary>
    public void QueueUpdate3D(TESObjectREFR? @ref, uint flags) =>
        Bindings.TaskQueueInterface.QueueUpdate3D(Handle, @ref?.Handle ?? 0, flags);

    /// <summary><c>RE::TaskQueueInterface::QueueWeaponFire(RE::TESObjectWEAP*, RE::TESObjectREFR*, RE::BGSEquipIndex, RE::TESAmmo*)</c></summary>
    public void QueueWeaponFire(TESObjectWEAP? weapon, TESObjectREFR? refObject, nint equipIndex, TESAmmo? ammo) =>
        Bindings.TaskQueueInterface.QueueWeaponFire(Handle, weapon?.Handle ?? 0, refObject?.Handle ?? 0, equipIndex, ammo?.Handle ?? 0);

    /// <summary><c>RE::TaskQueueInterface::TaskUnpackFunc(const RE::BSPackedTask*)</c></summary>
    public void TaskUnpackFunc(nint task) =>
        Bindings.TaskQueueInterface.TaskUnpackFunc(Handle, task);
}
