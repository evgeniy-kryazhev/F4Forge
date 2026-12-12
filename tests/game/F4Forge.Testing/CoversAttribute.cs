namespace F4Forge.Testing;

/// <summary>
/// Declares that a test verifies an SDK query, command or event contract.
/// Coverage counts a query or command only when the passing test also called
/// the contract's channel method successfully.
/// </summary>
/// <param name="contract">The contract type; an open generic such as <c>typeof(FormById&lt;&gt;)</c> is allowed.</param>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
public sealed class CoversAttribute(Type contract) : Attribute
{
    /// <summary>The covered contract type.</summary>
    public Type Contract { get; } = contract;
}
