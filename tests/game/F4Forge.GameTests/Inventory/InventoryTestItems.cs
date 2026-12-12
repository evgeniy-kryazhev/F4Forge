using F4Forge.Net.Inventory;
using F4Forge.Net.Inventory.Commands;
using F4Forge.Net.Inventory.Queries;
using F4Forge.Net.Objects;
using F4Forge.Net.Objects.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Inventory;

// Finds weapons and armor on the running installation instead of relying on fixed form IDs.
// Each candidate is tried on the player and removed again.
internal static class InventoryTestItems
{
    private const int MaxCandidates = 40;

    // A named weapon whose stacks carry object modifications, and so instance extra data.
    public static Form ModdedWeapon(GameTestContext test, Actor player)
    {
        foreach (var weapon in NamedForms(test, "WEAP").Take(MaxCandidates))
        {
            test.Messages.Execute(new AddItem(player, weapon, 1));
            var modded = test.Messages.Query(new GetInventoryItemStacks(player, weapon))
                .Any(stack => stack.Mods.Count > 0 && !stack.Equipped);
            RemoveWithConsole(test, weapon.FormId, 1);
            if (modded)
            {
                return weapon;
            }
        }
        test.Skip("No named weapon with object modifications was found.");
        throw new InvalidOperationException();
    }

    // A named armor that the player can wear: it occupies a body slot and AddWornItem equips it.
    // The caller restores the player's previous outfit.
    public static Form WearableArmor(GameTestContext test, Actor player)
    {
        var candidates = NamedForms(test, "ARMO")
            .Where(armor => test.Messages.Query(new DoArmorSlotsOverlap(armor, armor)))
            .Take(MaxCandidates);
        foreach (var armor in candidates)
        {
            var worn = test.Messages.Execute(new AddWornItem(player, armor, 1)) && IsWorn(test, player, armor);
            RemoveWithConsole(test, armor.FormId, 1);
            if (worn)
            {
                return armor;
            }
        }
        test.Skip("No named armor that the player can wear was found.");
        throw new InvalidOperationException();
    }

    public static bool IsWorn(GameTestContext test, Reference owner, Form item) =>
        test.Messages.Query(new GetInventoryItemStacks(owner, item)).Any(stack => stack.Equipped);

    public static void RemoveWithConsole(GameTestContext test, uint itemFormId, int count) =>
        test.Messages.Call<bool>("console.execute", new { Command = $"player.removeitem {itemFormId:X8} {count}" });

    private static IEnumerable<Form> NamedForms(GameTestContext test, string type)
    {
        int? offset = 0;
        while (offset is { } current)
        {
            var page = test.Messages.QueryPage(new FormsByType<Form>(type, current, FormPaging.MaxLimit));
            foreach (var form in page.Items.Where(form => !string.IsNullOrWhiteSpace(form.Snapshot.Name)))
            {
                yield return form;
            }
            offset = page.NextOffset;
        }
    }
}
