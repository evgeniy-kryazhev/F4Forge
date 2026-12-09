namespace F4Forge.GeneratorApi;

internal static class GeneratorTests
{
    internal static void Run(string root)
    {
        var fixtureDirectory = Path.Combine(root, "sdk/dotnet/tools/F4Forge.GeneratorApi/fixtures");
        var methods = Program.ReadMethods(Path.Combine(fixtureDirectory, "ApiFixture.h"),
            ["-x", "c++", "-std=c++23", "--target=x86_64-pc-windows-msvc"], fixtureDirectory);

        Require(methods.Count(method => method.Scope == "RE::Example" && method.Name == "Overload") == 2,
            "Overloads must be documented separately.");
        Require(methods.Any(method => method.Scope == "RE::Example" && method.Name == "Lookup"
            && method.Signature == "static Example *(int)"), "Static methods must retain their signatures.");
        Require(methods.Any(method => method.Name == "Evaluate" && method.Signature == "virtual bool () const"),
            "Virtual declarations must be documented.");
        Require(methods.Any(method => method.Name == "Identity" && method.Signature == "template: T (T)"),
            "Public templates must be documented.");
        Require(methods.Any(method => method.Scope == "RE::Box<T>" && method.Name == "Read"),
            "Methods in class templates must be documented.");
        Require(methods.Single(method => method.Name == "FreeFunction").Scope == "RE",
            "Repeated namespace declarations must be listed once.");
        Require(methods.All(method => method.Name is not ("HiddenMethod" or "ProtectedMethod" or "Field")),
            "Non-public methods and fields must not appear in the method list.");

        var output = Path.Combine(root, "build/api/self-test/api.md");
        MarkdownWriter.Write(methods, output, "../headers/");
        var original = File.ReadAllText(output);
        Require(original.Contains("## [`RE/ApiFixture.h`](../headers/ApiFixture.h)", StringComparison.Ordinal),
            "The report must link to the declaration header.");
        var timestamp = File.GetLastWriteTimeUtc(output);
        MarkdownWriter.Write(methods, output, "../headers/");
        Require(File.ReadAllText(output) == original && File.GetLastWriteTimeUtc(output) == timestamp,
            "Unchanged input must not rewrite the Markdown file.");

        const string uncheckedMethod = "- [ ] `Overload` — `int (int) const`";
        const string checkedMethod = "- [x] `Overload` — `int (int) const`";
        File.WriteAllText(output, original.Replace(uncheckedMethod, checkedMethod, StringComparison.Ordinal));
        MarkdownWriter.Write(methods, output, "../headers/");
        Require(File.ReadAllText(output).Contains(checkedMethod, StringComparison.Ordinal),
            "Regenerating must preserve a checked overload.");
        File.WriteAllText(output, original);
        Console.WriteLine("API generator tests passed.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
