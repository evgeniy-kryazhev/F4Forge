namespace F4Forge.Testing;

/// <summary>Names the suite that prefixes the names of a class's tests.</summary>
/// <param name="name">Suite name, such as <c>Actors</c> or <c>UI.Barter</c>.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class GameTestSuiteAttribute(string name) : Attribute
{
    /// <summary>Suite name used in test names and filters.</summary>
    public string Name { get; } = name;
}
