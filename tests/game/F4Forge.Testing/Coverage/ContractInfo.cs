namespace F4Forge.Testing.Coverage;

/// <summary>One public SDK contract that tests must cover.</summary>
/// <param name="Name">Full type name from <see cref="ContractNames"/>.</param>
/// <param name="Kind">Contract kind.</param>
/// <param name="Route">Channel method or event name, or <c>null</c> when it cannot be read without arguments.</param>
public sealed record ContractInfo(string Name, ContractKind Kind, string? Route);

/// <summary>The kinds of SDK contracts.</summary>
public enum ContractKind
{
    /// <summary>An <c>IQuery&lt;T&gt;</c>.</summary>
    Query,

    /// <summary>An <c>ICommand&lt;T&gt;</c>.</summary>
    Command,

    /// <summary>An <c>IGameEvent</c>.</summary>
    Event
}
