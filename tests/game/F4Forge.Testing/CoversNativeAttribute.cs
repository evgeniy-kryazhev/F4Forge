namespace F4Forge.Testing;

/// <summary>
/// Declares that a test exercises a CommonLibF4 function listed in <c>docs/api.md</c>,
/// written as <c>RE::Type::Method</c>.
/// </summary>
/// <param name="function">Qualified native function name.</param>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class CoversNativeAttribute(string function) : Attribute
{
    /// <summary>Qualified native function name.</summary>
    public string Function { get; } = function;
}
