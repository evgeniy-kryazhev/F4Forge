namespace F4Forge.AI;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::AITimer</c>.</summary>
public static class AITimer
{
    /// <summary><c>RE::AITimer::fTimer()</c></summary>
    public static float FTimer() =>
        Bindings.AITimer.FTimer();
}
