using System.Reflection;
using System.Runtime.CompilerServices;
using F4Forge.Net.Events;
using F4Forge.Net.Objects;
using F4Forge.Net.Operations;

namespace F4Forge.Testing.Coverage;

/// <summary>Lists the public query, command and event contracts of an SDK assembly.</summary>
public static class ContractCatalog
{
    /// <summary>Returns every concrete public contract in <paramref name="assembly"/>, ordered by name.</summary>
    public static IReadOnlyList<ContractInfo> Load(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var contracts = new List<ContractInfo>();
        foreach (var type in assembly.GetExportedTypes().Where(type => type.IsClass && !type.IsAbstract))
        {
            if (typeof(IGameEvent).IsAssignableFrom(type))
            {
                contracts.Add(new ContractInfo(ContractNames.Of(type), ContractKind.Event, ReadEventName(type)));
            }
            else if (Implements(type, typeof(ICommand<>)))
            {
                contracts.Add(new ContractInfo(ContractNames.Of(type), ContractKind.Command, ReadMethodName(type)));
            }
            else if (Implements(type, typeof(IQuery<>)))
            {
                contracts.Add(new ContractInfo(ContractNames.Of(type), ContractKind.Query, ReadMethodName(type)));
            }
        }
        return contracts.OrderBy(contract => contract.Name, StringComparer.Ordinal).ToArray();
    }

    private static bool Implements(Type type, Type genericInterface)
    {
        return type.GetInterfaces().Any(candidate =>
            candidate.IsGenericType && candidate.GetGenericTypeDefinition() == genericInterface);
    }

    private static string? ReadEventName(Type type)
    {
        return type.GetProperty(nameof(IGameEvent.EventName), BindingFlags.Public | BindingFlags.Static)?
            .GetValue(null) as string;
    }

    // Method names are constant expression bodies in SDK contracts, so they can be read
    // from an uninitialized instance. A contract that computes its name from arguments
    // has no route here and is covered by declaration alone.
    private static string? ReadMethodName(Type type)
    {
        try
        {
            var concrete = type.IsGenericTypeDefinition ? CloseWithForm(type) : type;
            if (concrete is null)
            {
                return null;
            }
            var instance = RuntimeHelpers.GetUninitializedObject(concrete);
            return concrete.GetProperty(nameof(IOperation.MethodName))?.GetValue(instance) as string;
        }
        catch (Exception exception) when (exception is ArgumentException or TargetInvocationException
                                              or NullReferenceException or NotSupportedException)
        {
            return null;
        }
    }

    private static Type? CloseWithForm(Type definition)
    {
        if (definition.GetGenericArguments().Length != 1)
        {
            return null;
        }
        return definition.MakeGenericType(typeof(Form));
    }
}
