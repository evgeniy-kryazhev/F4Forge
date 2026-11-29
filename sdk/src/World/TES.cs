namespace F4Forge.World;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Geometry;
using F4Forge.Rendering;

/// <summary>Typed view of <c>RE::TES</c>.</summary>
public sealed class TES : CommonLibObject
{
    internal TES(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static TES? FromHandle(nint address) => address == 0 ? null : new TES(address);

    /// <summary><c>RE::TES::ForEachReference(std::function&lt;RE::BSContainer::ForEachResult (RE::TESObjectREFR *)&gt;)</c></summary>
    public void ForEachReference(nint callback) =>
        Bindings.TES.ForEachReference(Handle, callback);

    /// <summary><c>RE::TES::ForEachReferenceInRange(const RE::NiPoint3&amp;, float, std::function&lt;RE::BSContainer::ForEachResult (RE::TESObjectREFR *)&gt;)</c></summary>
    public void ForEachReferenceInRange(NiPoint3 origin, float radius, nint callback)
    {
        ArgumentNullException.ThrowIfNull(origin);

        Bindings.TES.ForEachReferenceInRangeOverload9b1c1c2fe3711d5d(Handle, origin.Handle, radius, callback);
    }

    /// <summary><c>RE::TES::ForEachReferenceInRange(const RE::TESObjectREFR*, float, std::function&lt;RE::BSContainer::ForEachResult (RE::TESObjectREFR *)&gt;)</c></summary>
    public void ForEachReferenceInRange(TESObjectREFR? @ref, float radius, nint callback) =>
        Bindings.TES.ForEachReferenceInRangeOverloadb6211e87634b50d3(Handle, @ref?.Handle ?? 0, radius, callback);

    /// <summary><c>RE::TES::GetSingleton()</c></summary>
    public static TES? GetSingleton()
    {
        var result = Bindings.TES.GetSingleton();
        return TES.FromHandle(result);
    }

    /// <summary><c>RE::TES::ProcessEvent(const RE::BSResource::Archive2::StreamOpenedEvent &amp;, RE::BSTEventSource&lt;RE::BSResource::Archive2::StreamOpenedEvent&gt; *)</c></summary>
    public int ProcessEvent(nint @event, nint eventSource) =>
        Bindings.TES.ProcessEventOverloada92786809e30aa6e(Handle, @event, eventSource);

    /// <summary><c>RE::TES::ProcessEvent(const RE::PositionPlayerEvent&amp;, RE::BSTEventSource&lt;RE::PositionPlayerEvent&gt; *)</c></summary>
    public int ProcessEventOverload478b717d7a5cb40(nint @event, nint eventSource) =>
        Bindings.TES.ProcessEventOverload478b717d7a5cb40(Handle, @event, eventSource);

    /// <summary><c>RE::TES::UpdateMultiBoundVisibility(RE::BSCullingProcess*)</c></summary>
    public void UpdateMultiBoundVisibility(BSCullingProcess? cullingProcess) =>
        Bindings.TES.UpdateMultiBoundVisibility(Handle, cullingProcess?.Handle ?? 0);
}
