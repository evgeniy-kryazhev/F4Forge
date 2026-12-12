using System.Reflection;
using F4Forge.Testing.Coverage;

namespace F4Forge.Testing.Discovery;

/// <summary>Finds the methods marked with <see cref="GameTestAttribute"/> in an assembly.</summary>
public static class GameTestCatalog
{
    /// <summary>Returns the assembly's tests ordered by name. Invalid tests are returned with a problem.</summary>
    public static IReadOnlyList<GameTestCase> Discover(Assembly assembly, TimeSpan defaultTimeout)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var tests = new List<GameTestCase>();
        foreach (var type in assembly.GetTypes().Where(type => type.IsClass))
        {
            var suite = type.GetCustomAttribute<GameTestSuiteAttribute>()?.Name ?? type.Name;
            var methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            foreach (var method in methods)
            {
                var attribute = method.GetCustomAttribute<GameTestAttribute>();
                if (attribute is not null)
                {
                    tests.Add(Create(suite, type, method, attribute, defaultTimeout));
                }
            }
        }
        return MarkDuplicates(tests).OrderBy(test => test.Name, StringComparer.Ordinal).ToArray();
    }

    private static GameTestCase Create(string suite, Type type, MethodInfo method, GameTestAttribute attribute,
        TimeSpan defaultTimeout)
    {
        var timeout = attribute.TimeoutSeconds > 0 ? TimeSpan.FromSeconds(attribute.TimeoutSeconds) : defaultTimeout;
        var covers = method.GetCustomAttributes<CoversAttribute>()
            .Select(cover => ContractNames.Of(cover.Contract)).Distinct().ToArray();
        var coversNative = method.GetCustomAttributes<CoversNativeAttribute>()
            .Select(cover => cover.Function).Distinct().ToArray();
        return new GameTestCase($"{suite}.{method.Name}", method, timeout, covers, coversNative, FindProblem(type, method));
    }

    private static string? FindProblem(Type type, MethodInfo method)
    {
        if (!method.IsPublic || method.IsStatic)
        {
            return "A game test must be a public instance method.";
        }
        if (method.IsGenericMethodDefinition)
        {
            return "A game test cannot be generic.";
        }
        var parameters = method.GetParameters();
        if (parameters.Length != 1 || parameters[0].ParameterType != typeof(GameTestContext))
        {
            return "A game test must take exactly one GameTestContext parameter.";
        }
        if (method.ReturnType != typeof(void) && method.ReturnType != typeof(Task))
        {
            return "A game test must return void or Task.";
        }
        if (type.IsAbstract || type.ContainsGenericParameters || type.GetConstructor(Type.EmptyTypes) is null)
        {
            return "A game test class must be concrete and have a public parameterless constructor.";
        }
        return null;
    }

    private static IEnumerable<GameTestCase> MarkDuplicates(IEnumerable<GameTestCase> tests)
    {
        foreach (var group in tests.GroupBy(test => test.Name, StringComparer.Ordinal))
        {
            var duplicated = group.Count() > 1;
            foreach (var test in group)
            {
                yield return duplicated && test.Problem is null
                    ? new GameTestCase(test.Name, test.Method, test.Timeout, test.Covers, test.CoversNative,
                        "Another game test has the same name. Rename one or give its class a different suite.")
                    : test;
            }
        }
    }
}
