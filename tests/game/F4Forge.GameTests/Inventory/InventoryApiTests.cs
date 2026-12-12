using System.Diagnostics;
using F4Forge.Net.Actors.Commands;
using F4Forge.Net.Inventory;
using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Inventory.Events;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Inventory;

[GameTestSuite("Inventory")]
public sealed class InventoryApiTests
{
    // Fallout4.esm: bottle caps.
    private const uint Caps = 0x0000000F;

    [GameTest]
    [Covers(typeof(GetInventoryStackStatus)), Covers(typeof(SetStackEquipLocked))]
    [CoversNative("RE::BGSInventoryItem::IsEquipped"), CoversNative("RE::BGSInventoryItem::GetStackByID")]
    [CoversNative("RE::BGSInventoryItem::GetDisplayFullName"), CoversNative("RE::BGSInventoryItem::FindAndWriteStackData")]
    [CoversNative("RE::BGSInventoryItem::CheckExtraDataFunctor::CompareData")]
    [CoversNative("RE::BGSInventoryItem::StackDataCompareFunctor::UseDefaultStackIfNoMatch")]
    [CoversNative("RE::BGSInventoryItem::StackDataWriteFunctor::WriteDataImpl")]
    public void StackEquipLockIsWrittenAndRead(GameTestContext test)
    {
        // A weapon stack carries instance extra data, so the writer matches it by that list.
        var player = Player(test);
        var weapon = InventoryTestItems.ModdedWeapon(test, player);
        AddAndRemoveLater(test, player, weapon, 1);
        var stack = InventoryItemInstance.Of(player, FindStack(test, player, weapon.FormId, snapshot => !snapshot.Equipped));

        var before = test.Messages.Query(new GetInventoryStackStatus(stack));
        test.Assert.False(before.Equipped);
        test.Assert.True(before.DisplayName.Length > 0, "The stack has no display name.");

        // The cleanup unlocks the stack only if the test stopped while it was locked.
        var locked = false;
        test.OnCleanup(() =>
        {
            if (locked)
            {
                test.Messages.Execute(new SetStackEquipLocked(stack, Locked: false));
            }
        });
        locked = test.Messages.Execute(new SetStackEquipLocked(stack, Locked: true));
        test.Assert.True(locked);
        test.Assert.True(test.Messages.Query(new GetInventoryStackStatus(stack)).EquipStateLocked, "The lock was not written.");
        test.Assert.True(test.Messages.Execute(new SetStackEquipLocked(stack, Locked: false)));
        locked = false;
        test.Assert.False(test.Messages.Query(new GetInventoryStackStatus(stack)).EquipStateLocked, "The lock was not cleared.");
    }

    [GameTest]
    [Covers(typeof(SetItemDisplayName)), Covers(typeof(GetInventoryStackStatus))]
    [CoversNative("RE::TESObjectREFR::FindAndWriteStackDataForInventoryItem")]
    [CoversNative("RE::ExtraDataList::SetOverrideName")]
    public void DisplayNameIsWrittenToTheStack(GameTestContext test)
    {
        // A weapon stack carries instance extra data, which holds the display name.
        var player = Player(test);
        var weapon = InventoryTestItems.ModdedWeapon(test, player);
        AddAndRemoveLater(test, player, weapon, 1);
        var stack = InventoryItemInstance.Of(player, FindStack(test, player, weapon.FormId, snapshot => !snapshot.Equipped));

        // The name is longer than the small-string buffer, so it lives on the heap.
        const string name = "F4Forge renamed test weapon \u00e9\u00df";
        test.Assert.True(test.Messages.Execute(new SetItemDisplayName(stack, name)));
        test.Assert.Equal(name, test.Messages.Query(new GetInventoryStackStatus(stack)).DisplayName);
    }

    [GameTest]
    [Covers(typeof(SetStackEquipLocked)), Covers(typeof(GetInventoryItemStacks))]
    [CoversNative("RE::BGSInventoryItem::CheckStackIDFunctor::CompareData")]
    [CoversNative("RE::BGSInventoryItem::StackDataCompareFunctor::CompareData")]
    public void StackEquipLockMatchesStacksWithoutExtraData(GameTestContext test)
    {
        // Items added without extra data form stacks that the writer matches by position.
        var player = Player(test);
        var stimpak = VanillaForm(test, VanillaForms.Stimpak);
        AddAndRemoveLater(test, player, stimpak, 1);
        var snapshot = test.Messages.Query(new GetInventoryItemStacks(player, stimpak)).First(stack => !stack.Equipped);
        var stack = InventoryItemInstance.Of(player, snapshot);

        test.OnCleanup(() => test.Messages.Execute(new SetStackEquipLocked(stack, Locked: false)));
        test.Assert.True(test.Messages.Execute(new SetStackEquipLocked(stack, Locked: true)));
        test.Assert.True(test.Messages.Query(new GetInventoryStackStatus(stack)).EquipStateLocked, "The lock was not written.");
    }

    [GameTest]
    [Covers(typeof(GetAdjustedItemWeight)), Covers(typeof(GetItemDamageTypes)), Covers(typeof(GetItemResistances))]
    [CoversNative("RE::TESObjectREFR::AdjustItemWeight"), CoversNative("RE::PipboyInventoryUtils::FillDamageTypeInfo")]
    [CoversNative("RE::PipboyInventoryUtils::FillResistTypeInfo")]
    public void ItemCardValuesAreReported(GameTestContext test)
    {
        var player = Player(test);
        var weapon = InventoryTestItems.ModdedWeapon(test, player);
        AddAndRemoveLater(test, player, weapon, 1);
        var stack = InventoryItemInstance.Of(player, FindStack(test, player, weapon.FormId, snapshot => !snapshot.Equipped));

        var weight = test.Messages.Query(new GetAdjustedItemWeight(stack));
        test.Assert.True(weight.BaseWeight > 0 && weight.Weight >= 0, $"Unexpected weights {weight}.");
        var damage = test.Messages.Query(new GetItemDamageTypes(stack));
        test.Assert.True(damage.Count > 0 && damage.All(value => value.Value >= 0), "The weapon reports no damage.");
        foreach (var resistance in test.Messages.Query(new GetItemResistances(stack)))
        {
            test.Assert.True(float.IsFinite(resistance.Value), $"Resistance {resistance} is not finite.");
        }
    }

    [GameTest]
    [Covers(typeof(GetInventoryListEntry)), Covers(typeof(GetInventoryItemStacks)), Covers(typeof(GetInventoryItemTotals))]
    [CoversNative("RE::BGSInventoryList::FindItemIndex"), CoversNative("RE::BGSInventoryList::GetItemCount")]
    [CoversNative("RE::TESObjectREFR::GetInventoryObjectCount"), CoversNative("RE::BGSInventoryList::ForEachStack")]
    public void ListEntryAndStacksMatchTheTotals(GameTestContext test)
    {
        var player = Player(test);
        var stimpak = VanillaForm(test, VanillaForms.Stimpak);
        AddAndRemoveLater(test, player, stimpak, 2);

        var totals = test.Messages.Query(new GetInventoryItemTotals(player, stimpak));
        var entry = test.Messages.Query(new GetInventoryListEntry(player, stimpak));
        test.Assert.HasValue(entry.Index);
        test.Assert.Equal(totals.Count, entry.ListCount);
        test.Assert.Equal(totals.Count, entry.ObjectCount);

        var stacks = test.Messages.Query(new GetInventoryItemStacks(player, stimpak));
        test.Assert.Equal((int)totals.StackCount, stacks.Count);
        test.Assert.Equal(totals.Count, (uint)stacks.Sum(stack => stack.Count));
    }

    [GameTest]
    [Covers(typeof(AddInventoryListItem)), Covers(typeof(RemoveInventoryListItem)), Covers(typeof(RemoveInventoryListStack))]
    [CoversNative("RE::BGSInventoryList::AddItem2"), CoversNative("RE::BGSInventoryList::RemoveItem1")]
    public void ListItemsAreAddedAndRemoved(GameTestContext test)
    {
        var player = Player(test);
        var stimpak = VanillaForm(test, VanillaForms.Stimpak);
        AddAndRemoveLater(test, player, stimpak, 1);
        test.OnCleanup(() => RemoveWithConsole(test, VanillaForms.Stimpak, 3));
        var before = Count(test, player, stimpak);

        test.Assert.True(test.Messages.Execute(new AddInventoryListItem(player, stimpak, 3)));
        test.Assert.Equal(before + 3, Count(test, player, stimpak));
        test.Assert.True(test.Messages.Execute(new RemoveInventoryListItem(player, stimpak, 1)));
        test.Assert.Equal(before + 2, Count(test, player, stimpak));

        var stack = test.Messages.Query(new GetInventoryItemStacks(player, stimpak)).First(snapshot => !snapshot.Equipped);
        test.Assert.True(test.Messages.Execute(new RemoveInventoryListStack(InventoryItemInstance.Of(player, stack), 1)));
        test.Assert.Equal(before + 1, Count(test, player, stimpak));
    }

    [GameTest]
    [Covers(typeof(ClearInventoryList)), Covers(typeof(DestroyInventoryList)), Covers(typeof(CreateInventoryList))]
    public void ActorListsAreProtected(GameTestContext test)
    {
        var player = Player(test);
        var cleared = test.Assert.Throws<MessageException>(() => test.Messages.Execute(new ClearInventoryList(player)));
        test.Assert.True(cleared.Message.Contains("ResetInventory"), cleared.Message);
        test.Assert.Throws<MessageException>(() => test.Messages.Execute(new DestroyInventoryList(player)));
        // The player always has an inventory list, so creating one changes nothing.
        test.Assert.False(test.Messages.Execute(new CreateInventoryList(player)));
    }

    [GameTest]
    [Covers(typeof(AddContainerEntry)), Covers(typeof(AddContainerEntries)), Covers(typeof(RemoveContainerEntry))]
    [Covers(typeof(FillInventoryList)), Covers(typeof(GetContainerEntries))]
    [CoversNative("RE::TESContainer::AddObject"), CoversNative("RE::TESContainer::AddObjectsToContainer")]
    [CoversNative("RE::TESContainer::CopyObjectList"), CoversNative("RE::BGSInventoryList::BuildFromContainer")]
    public void EditedDefaultContentsFillAnInventory(GameTestContext test)
    {
        var player = Player(test);
        var stimpak = VanillaForm(test, VanillaForms.Stimpak);
        var caps = VanillaForm(test, Caps);
        var container = EmptyContainerBase(test);
        test.OnCleanup(() =>
        {
            test.Messages.Execute(new RemoveContainerEntry(container, stimpak));
            test.Messages.Execute(new RemoveContainerEntry(container, caps));
        });

        test.Assert.True(test.Messages.Execute(new AddContainerEntry(container, stimpak, 2)));
        test.Assert.True(test.Messages.Execute(new AddContainerEntries(container, [new NewContainerEntry(caps, 5)])));
        var entries = test.Messages.Query(new GetContainerEntries(container));
        test.Assert.Equal(2, entries.Count);

        var stimpaksBefore = Count(test, player, stimpak);
        var capsBefore = Count(test, player, caps);
        test.OnCleanup(() => RemoveWithConsole(test, VanillaForms.Stimpak, 2));
        test.OnCleanup(() => RemoveWithConsole(test, Caps, 5));
        test.Assert.True(test.Messages.Execute(new FillInventoryList(player, container)));
        test.Assert.Equal(stimpaksBefore + 2, Count(test, player, stimpak));
        test.Assert.Equal(capsBefore + 5, Count(test, player, caps));

        test.Assert.True(test.Messages.Execute(new RemoveContainerEntry(container, stimpak)));
        test.Assert.True(test.Messages.Execute(new RemoveContainerEntry(container, caps)));
        test.Assert.False(test.Messages.Execute(new RemoveContainerEntry(container, caps)));
        test.Assert.Equal(0, test.Messages.Query(new GetContainerEntries(container)).Count);
    }

    [GameTest]
    [Covers(typeof(SetInventoryItemHealth)), Covers(typeof(GetInventoryItemStacks))]
    [CoversNative("RE::BGSInventoryList::FindAndWriteStackDataForItem")]
    [CoversNative("RE::BGSInventoryList::StandardObjectCompareCallbackFn")]
    public void HealthIsWrittenToEveryStack(GameTestContext test)
    {
        var player = Player(test);
        var pistol = InventoryTestItems.ModdedWeapon(test, player);
        AddAndRemoveLater(test, player, pistol, 2);

        var written = test.Messages.Execute(new SetInventoryItemHealth(player, pistol, 0.5f));
        var stacks = test.Messages.Query(new GetInventoryItemStacks(player, pistol));
        // The engine may merge stacks once their health matches, so at least every
        // remaining stack was written.
        test.Assert.True(written >= stacks.Count, $"Wrote {written} of {stacks.Count} stacks.");
        foreach (var stack in stacks)
        {
            test.Assert.Near(0.5f, test.Assert.HasValue(stack.HealthPercent), 0.01f);
        }
    }

    [GameTest]
    [Covers(typeof(FindInventoryHandle)), Covers(typeof(GetInventoryHandleItem)), Covers(typeof(MergeInventoryHandleStacks))]
    [CoversNative("RE::BGSInventoryInterface::GetSingleton"), CoversNative("RE::BGSInventoryInterface::RequestInventoryItem")]
    [CoversNative("RE::BGSInventoryInterface::ForceMergeStacks")]
    public void HandlesNameTheirItems(GameTestContext test)
    {
        var player = Player(test);
        var stimpak = VanillaForm(test, VanillaForms.Stimpak);
        AddAndRemoveLater(test, player, stimpak, 1);
        test.Assert.Null(test.Messages.Query(new GetInventoryHandleItem(uint.MaxValue)));

        // The engine creates handles for items that menus have displayed.
        var found = test.Messages.Query(new FindInventoryHandle(player, stimpak));
        if (found is null)
        {
            test.Skip("The engine has no inventory handle for the player's stimpaks; open the Pip-Boy once and run again.");
        }
        var handle = found.Value;
        var item = test.Assert.NotNull(test.Messages.Query(new GetInventoryHandleItem(handle)));
        test.Assert.Equal(VanillaForms.Player, item.OwnerFormId);
        test.Assert.Equal(VanillaForms.Stimpak, item.ItemFormId);
        test.Assert.Equal(Count(test, player, stimpak), item.Count);
        test.Messages.Execute(new MergeInventoryHandleStacks(handle));
        test.Assert.Equal(item.Count, test.Assert.NotNull(test.Messages.Query(new GetInventoryHandleItem(handle))).Count);
    }

    [GameTest]
    [Covers(typeof(AddInventoryItem)), Covers(typeof(SetItemEquipLocked)), Covers(typeof(GetWeightInContainer))]
    [Covers(typeof(HasContainer))]
    [CoversNative("RE::TESObjectREFR::AddInventoryItem"), CoversNative("RE::TESObjectREFR::SetEquipStateLocked")]
    [CoversNative("RE::TESObjectREFR::GetWeightInContainer"), CoversNative("RE::TESObjectREFR::HasContainer")]
    public void ReferenceInventoryMethodsRun(GameTestContext test)
    {
        var player = Player(test);
        var stimpak = VanillaForm(test, VanillaForms.Stimpak);
        var before = Count(test, player, stimpak);
        test.OnCleanup(() => RemoveWithConsole(test, VanillaForms.Stimpak, 2));

        test.Assert.True(test.Messages.Execute(new AddInventoryItem(player, stimpak, 2)));
        test.Assert.Equal(before + 2, Count(test, player, stimpak));

        test.OnCleanup(() => test.Messages.Execute(new SetItemEquipLocked(player, stimpak, Locked: false)));
        test.Assert.True(test.Messages.Execute(new SetItemEquipLocked(player, stimpak, Locked: true)));
        test.Assert.True(test.Messages.Execute(new SetItemEquipLocked(player, stimpak, Locked: false)));

        test.Assert.True(float.IsFinite(test.Messages.Query(new GetWeightInContainer(player))));
        test.Assert.True(test.Messages.Query(new HasContainer(player)), "The player has no container.");
    }

    [GameTest]
    [Covers(typeof(AddWornItem)), Covers(typeof(RemoveAllWornObjects)), Covers(typeof(DoArmorSlotsOverlap))]
    [Covers(typeof(GetInventoryStackStatus))]
    [CoversNative("RE::TESObjectREFR::AddWornItem"), CoversNative("RE::TESObjectREFR::RemoveAllObjectsWorn")]
    [CoversNative("RE::PipboyInventoryUtils::DoSlotsOverlap")]
    public void WornItemsAreAddedAndRemoved(GameTestContext test)
    {
        var player = Player(test);
        var wornBefore = EquippedItemIds(test, player);
        test.OnCleanup(() => Reequip(test, player, wornBefore));
        var armor = InventoryTestItems.WearableArmor(test, player);
        test.Assert.True(test.Messages.Query(new DoArmorSlotsOverlap(armor, armor)), "An armor overlaps itself.");

        test.OnCleanup(() => RemoveWithConsole(test, armor.FormId, 1));
        test.Assert.True(test.Messages.Execute(new AddWornItem(player, armor, 1)));
        test.Assert.True(InventoryTestItems.IsWorn(test, player, armor), "The armor is not worn.");

        test.Assert.True(test.Messages.Execute(new RemoveAllWornObjects(player)));
        test.Assert.False(InventoryTestItems.IsWorn(test, player, armor), "The armor is still worn.");
    }

    [GameTest(TimeoutSeconds = 10)]
    [Covers(typeof(SendContainerChanged)), Covers(typeof(ContainerChangedEvent))]
    [CoversNative("RE::TESObjectREFR::SendContainerChangedEvent")]
    public async Task ContainerChangesAreAnnounced(GameTestContext test)
    {
        var (player, stimpak) = await test.Game(() => (Player(test), VanillaForm(test, VanillaForms.Stimpak)));
        var announced = test.ExpectEvent<ContainerChangedEvent>(change =>
            change.NewContainerFormId == VanillaForms.Player && change.ItemFormId == VanillaForms.Stimpak && change.Count == 3);

        await test.Game(() => test.Assert.True(test.Messages.Execute(new SendContainerChanged(stimpak, 3, null, player))));
        var change = await announced;
        test.Assert.Equal(0U, change.OldContainerFormId);
    }

    private static uint Count(GameTestContext test, Reference owner, Form item) =>
        test.Messages.Query(new GetInventoryItemTotals(owner, item)).Count;

    private static HashSet<uint> EquippedItemIds(GameTestContext test, Reference owner) =>
        AllStacks(test, owner).Where(stack => stack.Equipped).Select(stack => stack.ItemFormId).ToHashSet();

    // Equips one stack of every item that was worn before the test.
    private static void Reequip(GameTestContext test, Actor player, HashSet<uint> itemFormIds)
    {
        var worn = EquippedItemIds(test, player);
        foreach (var stack in AllStacks(test, player).Where(stack => itemFormIds.Contains(stack.ItemFormId)
                     && !worn.Contains(stack.ItemFormId)).DistinctBy(stack => stack.ItemFormId))
        {
            test.Messages.Execute(new EquipItem(InventoryItemInstance.Of(player, stack)));
        }
    }

    private static List<InventoryItemSnapshot> AllStacks(GameTestContext test, Reference owner)
    {
        var stacks = new List<InventoryItemSnapshot>();
        int? offset = 0;
        while (offset is { } current)
        {
            var page = test.Messages.Query(new GetInventoryItems(owner, current));
            stacks.AddRange(page.Items);
            offset = page.NextOffset;
        }
        return stacks;
    }

    private static InventoryItemSnapshot FindStack(GameTestContext test, Reference owner, uint itemFormId,
        Func<InventoryItemSnapshot, bool> match)
    {
        var found = AllStacks(test, owner).FirstOrDefault(snapshot => snapshot.ItemFormId == itemFormId && match(snapshot));
        if (found is null)
        {
            test.Fail($"No matching stack of {itemFormId:X8} in the inventory.");
            throw new UnreachableException();
        }
        return found;
    }

    // A container base form without default contents, so edits made by the test are its only entries.
    private static Form EmptyContainerBase(GameTestContext test)
    {
        int? offset = 0;
        while (offset is { } current)
        {
            var page = test.Messages.QueryPage(new FormsByType<Form>("CONT", current, FormPaging.MaxLimit));
            var empty = page.Items.FirstOrDefault(form => test.Messages.Query(new GetContainerEntries(form)).Count == 0);
            if (empty is not null)
            {
                return empty;
            }
            offset = page.NextOffset;
        }
        test.Skip("No container base form without default contents is loaded.");
        throw new UnreachableException();
    }

    private static void AddAndRemoveLater(GameTestContext test, Reference owner, Form item, int count)
    {
        test.OnCleanup(() => RemoveWithConsole(test, item.FormId, count));
        test.Assert.True(test.Messages.Execute(new AddItem(owner, item, count)));
    }

    private static void RemoveWithConsole(GameTestContext test, uint itemFormId, int count) =>
        test.Messages.Call<bool>("console.execute", new { Command = $"player.removeitem {itemFormId:X8} {count}" });

    private static Actor Player(GameTestContext test) => test.Assert.NotNull(test.Objects.Query(new GetPlayer()));

    private static Form VanillaForm(GameTestContext test, uint formId) =>
        test.Assert.NotNull(test.Objects.Query(new FormById<Form>(formId)));
}
