namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;

/// <summary>Typed view of <c>RE::CellAttachDetachEventSource::CellAttachDetachEventSourceSingleton</c>.</summary>
public sealed class CellAttachDetachEventSourceCellAttachDetachEventSourceSingleton : CommonLibObject
{
    internal CellAttachDetachEventSourceCellAttachDetachEventSourceSingleton(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static CellAttachDetachEventSourceCellAttachDetachEventSourceSingleton? FromHandle(nint address) => address == 0 ? null : new CellAttachDetachEventSourceCellAttachDetachEventSourceSingleton(address);

    /// <summary><c>RE::CellAttachDetachEventSource::CellAttachDetachEventSourceSingleton::GetSingleton()</c></summary>
    public static CellAttachDetachEventSourceCellAttachDetachEventSourceSingleton GetSingleton()
    {
        var result = Bindings.CellAttachDetachEventSourceCellAttachDetachEventSourceSingleton.GetSingleton();
        return new CellAttachDetachEventSourceCellAttachDetachEventSourceSingleton(result);
    }

    /// <summary>Enables SDK notifications from this live source. Call on its notifying thread.</summary>
    public void ObserveCellAttachDetachEvent() =>
        Events.CellAttachDetachEvent.ObserveCellAttachDetachEventSourceCellAttachDetachEventSourceSingletonSource(Handle);
}
