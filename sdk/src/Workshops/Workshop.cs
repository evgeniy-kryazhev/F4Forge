namespace F4Forge.Workshops;

using F4Forge.Bridge;
using F4Forge.Forms;
using F4Forge.Geometry;
using F4Forge.Handles;
using F4Forge.World;

/// <summary>Operations on <c>RE::Workshop</c>.</summary>
public static class Workshop
{
    /// <summary><c>RE::Workshop::FindNearestValidWorkshop(const RE::TESObjectREFR&amp;)</c></summary>
    public static TESObjectREFR? FindNearestValidWorkshop(TESObjectREFR refr)
    {
        ArgumentNullException.ThrowIfNull(refr);

        var result = Bindings.Workshop.FindNearestValidWorkshop(refr.Handle);
        return TESObjectREFR.FromHandle(result);
    }

    /// <summary><c>RE::Workshop::FreeBuild()</c></summary>
    public static bool FreeBuild() =>
        Bindings.Workshop.FreeBuild();

    /// <summary><c>RE::Workshop::GetCurrentPlacementItemData()</c></summary>
    public static WorkshopPlacementItemData? GetCurrentPlacementItemData()
    {
        var result = Bindings.Workshop.GetCurrentPlacementItemData();
        return WorkshopPlacementItemData.FromHandle(result);
    }

    /// <summary><c>RE::Workshop::GetCurrentRow()</c></summary>
    public static nint GetCurrentRow() =>
        Bindings.Workshop.GetCurrentRow();

    /// <summary><c>RE::Workshop::GetPlacementItem()</c></summary>
    public static WorldReferenceHandle? GetPlacementItem()
    {
        var result = Bindings.Workshop.GetPlacementItem();
        return WorldReferenceHandle.FromHandle(result);
    }

    /// <summary><c>RE::Workshop::GetSelectedWorkshopMenuNode(unsigned int, unsigned int &amp;)</c></summary>
    public unsafe static WorkshopWorkshopMenuNode? GetSelectedWorkshopMenuNode(uint row, ref uint column)
    {
        fixed (uint* columnPointer = &column)
        {
            var result = Bindings.Workshop.GetSelectedWorkshopMenuNode(row, (nint)columnPointer);
            return WorkshopWorkshopMenuNode.FromHandle(result);
        }
    }

    /// <summary><c>RE::Workshop::InitializePlacementReference(const RE::Workshop::ContextData &amp;, RE::TESBoundObject&amp;)</c></summary>
    public static void InitializePlacementReference(WorkshopContextData context, TESBoundObject @object)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(@object);

        Bindings.Workshop.InitializePlacementReference(context.Handle, @object.Handle);
    }

    /// <summary><c>RE::Workshop::IsLocationWithinBuildableArea(const RE::TESObjectREFR&amp;, const RE::NiPoint3&amp;)</c></summary>
    public static bool IsLocationWithinBuildableArea(TESObjectREFR workshop, NiPoint3 location)
    {
        ArgumentNullException.ThrowIfNull(workshop);
        ArgumentNullException.ThrowIfNull(location);

        return Bindings.Workshop.IsLocationWithinBuildableArea(workshop.Handle, location.Handle);
    }

    /// <summary><c>RE::Workshop::PlaceCurrentReference(const RE::Workshop::ContextData &amp;)</c></summary>
    public static bool PlaceCurrentReference(WorkshopContextData context)
    {
        ArgumentNullException.ThrowIfNull(context);

        return Bindings.Workshop.PlaceCurrentReference(context.Handle);
    }

    /// <summary><c>RE::Workshop::RegisterForItemDestroyed(RE::BSTEventSink&lt;RE::Workshop::ItemDestroyedEvent&gt; *)</c></summary>
    public static void RegisterForItemDestroyed(nint sink) =>
        Bindings.Workshop.RegisterForItemDestroyed(sink);

    /// <summary><c>RE::Workshop::RegisterForItemMoved(RE::BSTEventSink&lt;RE::Workshop::ItemMovedEvent&gt; *)</c></summary>
    public static void RegisterForItemMoved(nint sink) =>
        Bindings.Workshop.RegisterForItemMoved(sink);

    /// <summary><c>RE::Workshop::RegisterForItemPlaced(RE::BSTEventSink&lt;RE::Workshop::ItemPlacedEvent&gt; *)</c></summary>
    public static void RegisterForItemPlaced(nint sink) =>
        Bindings.Workshop.RegisterForItemPlaced(sink);

    /// <summary><c>RE::Workshop::RegisterForWorkshopModeEvent(RE::BSTEventSink&lt;RE::Workshop::WorkshopModeEvent&gt; *)</c></summary>
    public static void RegisterForWorkshopModeEvent(nint sink) =>
        Bindings.Workshop.RegisterForWorkshopModeEvent(sink);

    /// <summary><c>RE::Workshop::RequestExitWorkshop(bool)</c></summary>
    public static void RequestExitWorkshop(bool allowReEntry) =>
        Bindings.Workshop.RequestExitWorkshop(allowReEntry);

    /// <summary><c>RE::Workshop::ScrapReference(const RE::Workshop::ContextData &amp;, RE::BSPointerHandleSmartPointer&lt;RE::BSPointerHandleManagerInterface&lt;RE::TESObjectREFR, RE::HandleManager&gt;&gt; &amp;, RE::BSTArray&lt;RE::BSTTuple&lt;RE::TESBoundObject *, unsigned int&gt;, RE::BSTArrayHeapAllocator&gt; *)</c></summary>
    public static void ScrapReference(WorkshopContextData context, nint scrapRef, nint rewards)
    {
        ArgumentNullException.ThrowIfNull(context);

        Bindings.Workshop.ScrapReference(context.Handle, scrapRef, rewards);
    }

    /// <summary><c>RE::Workshop::SetSelectedEditItem(RE::BSPointerHandle&lt;RE::TESObjectREFR, RE::BSUntypedPointerHandle&lt;&gt;&gt;)</c></summary>
    public static void SetSelectedEditItem(WorldReferenceHandle refr)
    {
        ArgumentNullException.ThrowIfNull(refr);

        Bindings.Workshop.SetSelectedEditItem(refr.Handle);
    }

    /// <summary><c>RE::Workshop::StartWorkshop(RE::TESObjectREFR*)</c></summary>
    public static void StartWorkshop(TESObjectREFR? workshopRef) =>
        Bindings.Workshop.StartWorkshop(workshopRef?.Handle ?? 0);

    /// <summary><c>RE::Workshop::ToggleEditMode(const RE::Workshop::ContextData &amp;)</c></summary>
    public static void ToggleEditMode(WorkshopContextData context)
    {
        ArgumentNullException.ThrowIfNull(context);

        Bindings.Workshop.ToggleEditMode(context.Handle);
    }

    /// <summary><c>RE::Workshop::UnregisterForItemDestroyed(RE::BSTEventSink&lt;RE::Workshop::ItemDestroyedEvent&gt; *)</c></summary>
    public static void UnregisterForItemDestroyed(nint sink) =>
        Bindings.Workshop.UnregisterForItemDestroyed(sink);

    /// <summary><c>RE::Workshop::UnregisterForItemMoved(RE::BSTEventSink&lt;RE::Workshop::ItemMovedEvent&gt; *)</c></summary>
    public static void UnregisterForItemMoved(nint sink) =>
        Bindings.Workshop.UnregisterForItemMoved(sink);

    /// <summary><c>RE::Workshop::UnregisterForItemPlaced(RE::BSTEventSink&lt;RE::Workshop::ItemPlacedEvent&gt; *)</c></summary>
    public static void UnregisterForItemPlaced(nint sink) =>
        Bindings.Workshop.UnregisterForItemPlaced(sink);

    /// <summary><c>RE::Workshop::UnregisterForWorkshopModeEvent(RE::BSTEventSink&lt;RE::Workshop::WorkshopModeEvent&gt; *)</c></summary>
    public static void UnregisterForWorkshopModeEvent(nint sink) =>
        Bindings.Workshop.UnregisterForWorkshopModeEvent(sink);

    /// <summary><c>RE::Workshop::UpdateActiveEdit(const RE::Workshop::ContextData &amp;, bool)</c></summary>
    public static void UpdateActiveEdit(WorkshopContextData context, bool multiselect)
    {
        ArgumentNullException.ThrowIfNull(context);

        Bindings.Workshop.UpdateActiveEdit(context.Handle, multiselect);
    }

    /// <summary><c>RE::Workshop::WorkshopCanShowRecipe(RE::BGSConstructibleObject*, RE::BGSKeyword*)</c></summary>
    public static bool WorkshopCanShowRecipe(BGSConstructibleObject? recipe, BGSKeyword? filter) =>
        Bindings.Workshop.WorkshopCanShowRecipe(recipe?.Handle ?? 0, filter?.Handle ?? 0);
}
