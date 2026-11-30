namespace F4Forge.Workshops;

using F4Forge.Actors;
using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::Workshop::ContextData</c>.</summary>
public sealed class WorkshopContextData : CommonLibObject
{
    internal WorkshopContextData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static WorkshopContextData? FromHandle(nint address) => address == 0 ? null : new WorkshopContextData(address);

    /// <summary><c>RE::Workshop::ContextData::ContextData(RE::Actor*)</c></summary>
    public static OwnedValue<WorkshopContextData> Create(Actor? actor)
    {
        var result = Bindings.WorkshopContextData.CreateOverload8ce593962a632990(actor?.Handle ?? 0);
        return OwnedValue<WorkshopContextData>.Create(result, static address => new WorkshopContextData(address));
    }
}
