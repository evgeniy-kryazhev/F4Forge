using F4Forge.Net.Diagnostics.Queries;
using F4Forge.Net.Operations;
using F4Forge.Testing;

namespace F4Forge.GameTests.Diagnostics;

[GameTestSuite("Diagnostics")]
public sealed class DiagnosticsTests
{
    [GameTest]
    [Covers(typeof(GetHookStatuses))]
    public void EveryHookIsActive(GameTestContext test)
    {
        var hooks = test.Messages.Query(new GetHookStatuses());
        test.Assert.True(hooks.Length > 0, "No hook reported its status.");
        var broken = hooks.Where(hook => hook.State != "active").Select(hook => $"{hook.Name}: {hook.State} {hook.Detail}");
        test.Assert.Equal("", string.Join("; ", broken));
    }

    [GameTest]
    [Covers(typeof(GetRegisteredMethods))]
    public void FrameworkRoutesAreRegistered(GameTestContext test)
    {
        var methods = test.Messages.Query(new GetRegisteredMethods());
        test.Assert.True(methods.Contains("forms.player"));
        test.Assert.True(methods.Contains("console.execute"));
    }
}
