using System.Text.Json;
using F4Forge.Net.Plugins;
using F4Forge.Net.UI;

namespace F4Forge.Net.Tests;

public sealed partial class ChannelTests
{
    [Fact]
    public void BarterQueriesPreserveMissingReferencesAndSignedResults()
    {
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var barter = new GameBarterMenu(context);
        BarterVendor? vendor = new(0xff001234, null);
        using var activeVendor = _channel.Register<object?, BarterVendor?>("ui.barter.get_active_vendor", _ => vendor);
        using var caps = _channel.Register<object?, long>("ui.barter.get_caps_owed_by_player", _ => -4_294_967_296L);

        Assert.Equal(vendor, barter.GetActiveBarterVendor());
        vendor = new(null, 0xff005678);
        Assert.Equal(vendor, barter.GetActiveBarterVendor());
        vendor = null;
        Assert.Null(barter.GetActiveBarterVendor());
        Assert.Equal(-4_294_967_296L, barter.GetCapsOwedByPlayer());
    }

    [Fact]
    public void BarterRowsAndMessagesPreserveSideAndPayload()
    {
        var context = new PluginContext(Path.GetTempPath(), _channel, _channel, _channel.Serializer);
        var barter = new GameBarterMenu(context);
        using var row = _channel.Register<JsonElement, BarterInventoryEntry?>(
            "ui.barter.get_inventory_item_by_list_index", args =>
            {
                Assert.True(args.GetProperty("inContainer").GetBoolean());
                return args.GetProperty("index").GetUInt32() == 5
                    ? new BarterInventoryEntry(uint.MaxValue, [0, 256, ushort.MaxValue])
                    : null;
            });
        using var message = _channel.Register<JsonElement, int>("ui.barter.process_message", args =>
        {
            if (args.GetProperty("messageType").GetInt32() == 7)
            {
                Assert.False(args.GetProperty("inContainer").GetBoolean());
                return 0;
            }
            Assert.Equal(11, args.GetProperty("messageType").GetInt32());
            Assert.Equal(JsonValueKind.Null, args.GetProperty("inContainer").ValueKind);
            return 2;
        });
        using var populate = _channel.Register<JsonElement, object>("ui.barter.populate_menu_obj", args =>
        {
            Assert.False(args.GetProperty("inContainer").GetBoolean());
            Assert.Equal(3U, args.GetProperty("index").GetUInt32());
            return new Dictionary<string, object> { ["ItemName"] = "Example Ω", ["caps"] = new[] { 10, 20 } };
        });

        var entry = Assert.IsType<BarterInventoryEntry>(barter.GetInventoryItemByListIndex(true, 5));
        Assert.Equal(uint.MaxValue, entry.InventoryItemHandle);
        Assert.Equal(new ushort[] { 0, 256, ushort.MaxValue }, entry.StackIndices);
        Assert.Null(barter.GetInventoryItemByListIndex(true, uint.MaxValue));
        Assert.Equal(BarterMessageResult.Handled, barter.ProcessMessage(BarterMessageType.InventoryUpdate, false));
        Assert.Equal(BarterMessageResult.PassOn, barter.ProcessMessage(BarterMessageType.UpdateController));
        var fields = barter.PopulateMenuObj(false, 3);
        Assert.Equal("Example Ω", fields["ItemName"].GetString());
        Assert.Equal(20, fields["caps"][1].GetInt32());
    }
}
