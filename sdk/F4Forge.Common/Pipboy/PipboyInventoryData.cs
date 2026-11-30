namespace F4Forge.Pipboy;

using F4Forge.Bridge;
using F4Forge.CommonLib;
using F4Forge.Inventory;
using F4Forge.Strings;

/// <summary>Typed view of <c>RE::PipboyInventoryData</c>.</summary>
public sealed class PipboyInventoryData : CommonLibObject
{
    internal PipboyInventoryData(nint address) : base(address) { }

    /// <summary>Wraps a borrowed address of this exact native type. Zero returns null.</summary>
    public static PipboyInventoryData? FromHandle(nint address) => address == 0 ? null : new PipboyInventoryData(address);

    /// <summary>Views the same native address as its primary PipboyDataGroup base subobject.</summary>
    public PipboyDataGroup AsPipboyDataGroup() => ShareLifetime(new PipboyDataGroup(Handle));

    /// <summary><c>RE::PipboyInventoryData::AddItemCardInfoEntry(const RE::detail::BSFixedString&lt;char, true&gt; *, float, RE::PipboyArray*)</c></summary>
    public void AddItemCardInfoEntry(DetailBSFixedStringOfCharAndTrue? @string, float @value, nint itemCardSection) =>
        Bindings.PipboyInventoryData.AddItemCardInfoEntry(Handle, @string?.Handle ?? 0, @value, itemCardSection);

    /// <summary><c>RE::PipboyInventoryData::BaseAddItemCardInfoEntry(const RE::detail::BSFixedString&lt;char, true&gt; *, RE::PipboyArray*)</c></summary>
    public PipboyObject? BaseAddItemCardInfoEntry(DetailBSFixedStringOfCharAndTrue? @string, nint itemCardSection)
    {
        var result = Bindings.PipboyInventoryData.BaseAddItemCardInfoEntry(Handle, @string?.Handle ?? 0, itemCardSection);
        return ShareLifetime(PipboyObject.FromHandle(result));
    }

    /// <summary><c>RE::PipboyInventoryData::DoClearData()</c></summary>
    public void DoClearData() =>
        Bindings.PipboyInventoryData.DoClearData(Handle);

    /// <summary><c>RE::PipboyInventoryData::DoClearSink()</c></summary>
    public void DoClearSink() =>
        Bindings.PipboyInventoryData.DoClearSink(Handle);

    /// <summary><c>RE::PipboyInventoryData::Populate(bool)</c></summary>
    public void Populate(bool arg1) =>
        Bindings.PipboyInventoryData.Populate(Handle, arg1);

    /// <summary><c>RE::PipboyInventoryData::PopulateItemCardInfo(const RE::BGSInventoryItem*, const RE::BGSInventoryItem::Stack *, RE::PipboyObject*)</c></summary>
    public void PopulateItemCardInfo(BGSInventoryItem? inventoryItem, BGSInventoryItemStack? stack, PipboyObject? data) =>
        Bindings.PipboyInventoryData.PopulateItemCardInfo(Handle, inventoryItem?.Handle ?? 0, stack?.Handle ?? 0, data?.Handle ?? 0);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::ActorEquipManagerEvent::Event &amp;, RE::BSTEventSource&lt;RE::ActorEquipManagerEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload92ad39f1aa580b21(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverload862e46a5057db835(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::ActorValueEvents::ActorValueChangedEvent &amp;, RE::BSTEventSource&lt;RE::ActorValueEvents::ActorValueChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverloadf4fc45cf1b7b057(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverload411b3a0d359b4ff9(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::BGSInventoryItemEvent::Event &amp;, RE::BSTEventSource&lt;RE::BGSInventoryItemEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverload60d7389a7cfcd397(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverloadc252e132c2abb935(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::BGSInventoryListEvent::Event &amp;, RE::BSTEventSource&lt;RE::BGSInventoryListEvent::Event&gt; *)</c></summary>
    public int ProcessEventOverloadb98b3189c9e6bb1(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverload5a6657a57515e591(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::FavoriteMgr_Events::ComponentFavoriteEvent &amp;, RE::BSTEventSource&lt;RE::FavoriteMgr_Events::ComponentFavoriteEvent&gt; *)</c></summary>
    public int ProcessEventOverload4a4c7309e817472f(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverloadd8ea31c99f2b29b1(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::HolotapeStateChanged::Event &amp;, RE::BSTEventSource&lt;RE::HolotapeStateChanged::Event&gt; *)</c></summary>
    public int ProcessEventOverload1ad7455a4aad6511(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverload76f4709516a7f7f3(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::InventoryInterface::FavoriteChangedEvent &amp;, RE::BSTEventSource&lt;RE::InventoryInterface::FavoriteChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverloadb760d77d06c47bb3(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverload9de1c09d1081a4a1(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::PerkValueEvents::PerkEntryUpdatedEvent &amp;, RE::BSTEventSource&lt;RE::PerkValueEvents::PerkEntryUpdatedEvent&gt; *)</c></summary>
    public int ProcessEventOverload8c24e2f43c303ad7(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverload9dda680630cc5241(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::PerkValueEvents::PerkValueChangedEvent &amp;, RE::BSTEventSource&lt;RE::PerkValueEvents::PerkValueChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverloadbe4b916306c8a117(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverloadbd4f490bf87a7e99(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::PipboyValueChangedEvent&amp;, RE::BSTEventSource&lt;RE::PipboyValueChangedEvent&gt; *)</c></summary>
    public int ProcessEventOverload68125ddcfc245085(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverload31bcae11933adb85(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::ProcessEvent(const RE::PlayerDifficultySettingChanged::Event &amp;, RE::BSTEventSource&lt;RE::PlayerDifficultySettingChanged::Event&gt; *)</c></summary>
    public int ProcessEventOverloada1cf73f93c5f63c9(nint @event, nint source) =>
        Bindings.PipboyInventoryData.ProcessEventOverload2050027af8900961(Handle, @event, source);

    /// <summary><c>RE::PipboyInventoryData::QueueItemCardRepopulate(RE::ENUM_FORM_ID)</c></summary>
    public void QueueItemCardRepopulate(int formType) =>
        Bindings.PipboyInventoryData.QueueItemCardRepopulate(Handle, formType);

    /// <summary><c>RE::PipboyInventoryData::RepopulateItemCardOnSection(RE::ENUM_FORM_ID)</c></summary>
    public void RepopulateItemCardOnSection(int itemTypeID) =>
        Bindings.PipboyInventoryData.RepopulateItemCardOnSection(Handle, itemTypeID);
}
