namespace F4Forge.Net.Interception;

/// <summary>Console decisions layered over the shared, plugin-owned interceptor service.</summary>
public static class ConsoleInterceptorExtensions
{
    /// <summary>Registers a console decision in registration order; Skip ends the chain.</summary>
    /// <param name="interceptors">The plugin-owned interceptor service.</param>
    /// <param name="handler">Synchronous callback, valid only during the intercepted call.</param>
    /// <returns>A registration disposed automatically on startup failure or shutdown.</returns>
    public static IDisposable OnConsoleCommandExecuting(this GameInterception interceptors,
        Action<ConsoleCommandInterception> handler)
    {
        ArgumentNullException.ThrowIfNull(interceptors);
        return interceptors.Register<Invocation, ConsoleCommandInterception, Decision>("console.command.executing", handler,
            static input => new ConsoleCommandInterception(input.OriginalCommand, input.Command, input.SelectedReferenceFormId),
            static context => new Decision(context.Command, context.Skip));
    }

    private sealed record Invocation(string OriginalCommand, string Command, uint SelectedReferenceFormId);
    private sealed record Decision(string Command, bool Skip);
}
