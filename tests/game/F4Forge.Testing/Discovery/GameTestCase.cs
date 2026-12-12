using System.Reflection;

namespace F4Forge.Testing.Discovery;

/// <summary>One discovered in-game test.</summary>
public sealed class GameTestCase
{
    internal GameTestCase(string name, MethodInfo method, TimeSpan timeout, IReadOnlyList<string> covers,
        IReadOnlyList<string> coversNative, string? problem)
    {
        Name = name;
        Method = method;
        Timeout = timeout;
        Covers = covers;
        CoversNative = coversNative;
        Problem = problem;
    }

    /// <summary>Full test name: <c>Suite.Method</c>.</summary>
    public string Name { get; }

    /// <summary>The test method.</summary>
    public MethodInfo Method { get; }

    /// <summary>Maximum duration of the test body.</summary>
    public TimeSpan Timeout { get; }

    /// <summary>Full names of the SDK contracts declared through <see cref="CoversAttribute"/>.</summary>
    public IReadOnlyList<string> Covers { get; }

    /// <summary>Native functions declared through <see cref="CoversNativeAttribute"/>.</summary>
    public IReadOnlyList<string> CoversNative { get; }

    /// <summary>Why the test cannot run, or <c>null</c> when it is valid.</summary>
    public string? Problem { get; }

    /// <summary>True when the test body returns a task and runs off the game thread.</summary>
    public bool IsAsync => Method.ReturnType == typeof(Task);
}
