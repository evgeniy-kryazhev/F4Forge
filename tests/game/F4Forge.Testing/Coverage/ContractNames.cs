namespace F4Forge.Testing.Coverage;

/// <summary>Gives SDK contract types one stable name; a generic contract is named by its definition.</summary>
public static class ContractNames
{
    /// <summary>Returns the contract's full type name, such as <c>F4Forge.Net.Objects.Queries.FormById`1</c>.</summary>
    public static string Of(Type contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        var definition = contract.IsGenericType ? contract.GetGenericTypeDefinition() : contract;
        return definition.FullName ?? definition.Name;
    }
}
