namespace F4Forge.Generator.Parser.Model;

public sealed record NativeCompatibilityAbi(
    IReadOnlyList<NativeCompatibilityAlias> Aliases,
    IReadOnlyList<NativeCompatibilityMethod> Methods);

public sealed record NativeCompatibilityAlias(string Namespace, string Name, string Type);

public enum NativeCompatibilityMethodKind
{
    Constructor,
    Function,
    AdlOperator,
}

public sealed record NativeCompatibilityMethod(
    string Route,
    NativeCompatibilityMethodKind Kind,
    string Target,
    string Result,
    IReadOnlyList<string> Arguments,
    string ManagedName,
    string ManagedResult,
    IReadOnlyList<string> ManagedArguments)
{
    public string? Owner { get; init; }
    public string Qualifiers { get; init; } = "";
    public IReadOnlyList<NativeCompatibilityCallback> Callbacks { get; init; } = [];
}

public sealed record NativeCompatibilityCallback(
    int Index, string Result, IReadOnlyList<string> Arguments, string Channel);
