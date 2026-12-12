using System.Diagnostics;
using F4Forge.Net.Inventory;
using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Messaging;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Net.Player.Queries;
using F4Forge.Testing;

namespace F4Forge.GameTests.Inventory;

[GameTestSuite("Inventory")]
public sealed class InventoryStateTests
{
    // Fallout4.esm: bottle caps.
    private const uint Caps = 0x0000000F;

    [GameTest]
    [Covers(typeof(GetInventoryItemTotals)), Covers(typeof(AddItem))]
    [CoversNative("RE::BGSInventoryItem::GetCount"), CoversNative("RE::BGSInventoryItem::GetStackCount")]
    [CoversNative("RE::BGSInventoryItem::GetTotalWeight"), CoversNative("RE::BGSInventoryList::GetQuestItemCount")]
    public void TotalsMatchTheItemCount(GameTestContext test)
    {
        var player = Player(test);
        var stimpak = VanillaForm(test, VanillaForms.Stimpak);
        AddAndRemoveLater(test, player, stimpak, 2);

        var totals = test.Messages.Query(new GetInventoryItemTotals(player, stimpak));
        test.Assert.Equal(test.Messages.Query(new GetItemCount(player, stimpak)) ?? 0, totals.Count);
        test.Assert.True(totals.StackCount >= 1, $"Expected at least one stack, got {totals.StackCount}.");
        test.Assert.True(totals.TotalWeight >= 0, $"Expected a non-negative weight, got {totals.TotalWeight}.");
        test.Assert.Equal(0U, totals.QuestItemCount);
    }

    [GameTest]
    [Covers(typeof(GetGoldAmount)), Covers(typeof(AddItem))]
    [CoversNative("RE::TESObjectREFR::GetGoldAmount")]
    public void GoldAmountCountsCaps(GameTestContext test)
    {
        var player = Player(test);
        var caps = VanillaForm(test, Caps);
        var before = test.Messages.Query(new GetGoldAmount(player));
        AddAndRemoveLater(test, player, caps, 25);

        test.Assert.Equal(before + 25, test.Messages.Query(new GetGoldAmount(player)));
    }

    [GameTest]
    [Covers(typeof(GetContainerEntries))]
    [CoversNative("RE::TESContainer::ForEachContainerObject")]
    public void ContainerEntriesNameExistingForms(GameTestContext test)
    {
        var entries = test.Messages.Query(new GetContainerEntries(Player(test)));
        foreach (var entry in entries)
        {
            test.Assert.NotNull(test.Objects.Query(new FormById<Form>(entry.ItemFormId)));
        }
    }

    [GameTest]
    [Covers(typeof(GetContainerEntries))]
    public void ContainerEntriesRejectFormsWithoutContents(GameTestContext test)
    {
        var exception = test.Assert.Throws<MessageException>(
            () => test.Messages.Query(new GetContainerEntries(VanillaForm(test, VanillaForms.Stimpak))));
        test.Assert.True(exception.Message.Contains("container contents"), exception.Message);
    }

    [GameTest]
    [Covers(typeof(MergeInventoryStacks)), Covers(typeof(GetInventoryItemTotals))]
    [CoversNative("RE::BGSInventoryItem::MergeStacks")]
    public void MergeKeepsTheItemCount(GameTestContext test)
    {
        var player = Player(test);
        var stimpak = VanillaForm(test, VanillaForms.Stimpak);
        AddAndRemoveLater(test, player, stimpak, 2);
        var before = test.Messages.Query(new GetInventoryItemTotals(player, stimpak));

        test.Assert.True(test.Messages.Execute(new MergeInventoryStacks(player, stimpak)));
        var after = test.Messages.Query(new GetInventoryItemTotals(player, stimpak));
        test.Assert.Equal(before.Count, after.Count);
        test.Assert.True(after.StackCount <= before.StackCount, $"Stacks grew from {before.StackCount} to {after.StackCount}.");
    }

    [GameTest]
    [Covers(typeof(SetItemHealth)), Covers(typeof(GetInventoryItems)), Covers(typeof(AddItem))]
    [CoversNative("RE::BGSInventoryItem::SetHealthFunctor::WriteDataImpl")]
    public void SetItemHealthChangesTheCondition(GameTestContext test)
    {
        var player = Player(test);
        var pistol = InventoryTestItems.ModdedWeapon(test, player);
        AddAndRemoveLater(test, player, pistol, 1);
        var stack = FindStack(test, player, pistol.FormId, snapshot => !snapshot.Equipped);

        test.Assert.True(test.Messages.Execute(new SetItemHealth(InventoryItemInstance.Of(player, stack), 0.5f)));
        var changed = FindStack(test, player, pistol.FormId,
            snapshot => snapshot.HealthPercent is { } health && MathF.Abs(health - 0.5f) < 0.01f);
        test.Assert.Near(0.5f, test.Assert.HasValue(changed.HealthPercent), 0.01f);
    }

    private static InventoryItemSnapshot FindStack(GameTestContext test, Reference owner, uint itemFormId,
        Func<InventoryItemSnapshot, bool> match)
    {
        int? offset = 0;
        while (offset is { } current)
        {
            var page = test.Messages.Query(new GetInventoryItems(owner, current));
            var found = page.Items.FirstOrDefault(snapshot => snapshot.ItemFormId == itemFormId && match(snapshot));
            if (found is not null)
            {
                return found;
            }
            offset = page.NextOffset;
        }
        test.Fail($"No matching stack of {itemFormId:X8} in the inventory.");
        throw new UnreachableException();
    }

    private static void AddAndRemoveLater(GameTestContext test, Reference owner, Form item, int count)
    {
        test.OnCleanup(() => test.Messages.Call<bool>("console.execute", new { Command = $"player.removeitem {item.FormId:X8} {count}" }));
        test.Assert.True(test.Messages.Execute(new AddItem(owner, item, count)));
    }

    private static Actor Player(GameTestContext test) => test.Assert.NotNull(test.Objects.Query(new GetPlayer()));

    private static Form VanillaForm(GameTestContext test, uint formId) =>
        test.Assert.NotNull(test.Objects.Query(new FormById<Form>(formId)));
}
