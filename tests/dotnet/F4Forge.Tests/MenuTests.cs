namespace F4Forge.Tests;

using F4Forge.Bridge;
using F4Forge.UI;

public sealed class MenuTests
{
    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData("PauseMenu\0extra")]
    public void InvalidMenuNamesAreRejectedBeforeCallingTheGame(string name)
    {
        Assert.Throws<ArgumentException>(() => Menus.IsOpen(name));
    }

    [Fact]
    public void EarlySubscriptionAttachesWhenTheUiBecomesAvailable()
    {
        nint ui = 0;
        var observed = new List<nint>();
        var notifications = new MenuNotifications(() => ui, observed.Add);
        var received = new List<Events.MenuOpenCloseEvent>();
        var opened = new Events.MenuOpenCloseEvent(true) { MenuName = "PipboyMenu" };
        var closed = opened with { Opening = false };
        void OnChange(object? sender, Events.MenuOpenCloseEvent change) => received.Add(change);

        notifications.Add(OnChange);
        try
        {
            AdvanceMenus();
            Assert.Empty(observed);
            ui = 123;
            AdvanceMenus();
            AdvanceMenus();
            Assert.Equal(ui, Assert.Single(observed));
            Bridge.Publish(Events.MenuOpenCloseEvent.Name, ui, opened);
            Bridge.Publish(Events.MenuOpenCloseEvent.Name, ui, closed);
        }
        finally
        {
            notifications.Remove(OnChange);
        }
        Bridge.Publish(Events.MenuOpenCloseEvent.Name, ui, opened);
        Assert.Equal([opened, closed], received);
    }

    [Fact]
    public void FailedRegistrationLeavesNoHandlerAndAllowsAnotherSubscription()
    {
        var reject = true;
        var calls = 0;
        void Observe(nint ui)
        {
            Assert.Equal((nint)1, ui);
            if (reject)
            {
                throw new InvalidOperationException();
            }
        }
        void OnChange(object? sender, Events.MenuOpenCloseEvent change) => calls++;

        var notifications = new MenuNotifications(() => 1, Observe);
        Assert.Throws<InvalidOperationException>(() => notifications.Add(OnChange));
        reject = false;
        notifications.Add(OnChange);
        try
        {
            Bridge.Publish(Events.MenuOpenCloseEvent.Name, null, new Events.MenuOpenCloseEvent(true));
            Assert.Equal(1, calls);
        }
        finally
        {
            notifications.Remove(OnChange);
        }
    }

    private static void AdvanceMenus() =>
        Bridge.Publish(Events.UIAdvanceMenusFunctionCompleteEvent.Name, null, new Events.UIAdvanceMenusFunctionCompleteEvent());
}
