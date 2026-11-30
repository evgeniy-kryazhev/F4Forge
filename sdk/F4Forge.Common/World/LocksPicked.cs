namespace F4Forge.World;

using F4Forge.Bridge;

/// <summary>Operations on <c>RE::LocksPicked</c>.</summary>
public static class LocksPicked
{
    /// <summary><c>RE::LocksPicked::GetEventSource()</c></summary>
    public static nint GetEventSource() =>
        Bindings.LocksPicked.GetEventSource();
}
