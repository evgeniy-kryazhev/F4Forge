using F4Forge.Net.Actors.Events;

namespace F4Forge.GeneratorApi;

internal static class EventGeneratorTests
{
    internal static void Run(string root)
    {
        var fixtureDirectory = Path.Combine(root, "sdk/dotnet/tools/F4Forge.GeneratorApi/fixtures");
        var (methods, nativeEvents) = Program.ReadApi(Path.Combine(fixtureDirectory, "EventFixture.h"),
            ["-x", "c++", "-std=c++23", "--target=x86_64-pc-windows-msvc"], fixtureDirectory);
        string[] expected =
        [
            "RE::Events::Menu", "RE::Events::Ready", "RE::Events::Seen",
            "RE::Events::Typed<float>", "RE::Events::Typed<int>", "RE::Events::Value"
        ];
        Require(nativeEvents.Select(entry => entry.Name).SequenceEqual(expected),
            "Only distinct concrete payloads from event source declarations and sink bases should be listed.");
        var menu = nativeEvents.Single(entry => entry.Name == expected[0]);
        Require(menu.Header == "EventFixture.h" && menu.Sources.Select(source => source.Declaration).SequenceEqual(
            ["RE::Host (base)", "RE::Host::Access", "RE::Host::field"]),
            "Bases, return types, and fields aliasing event sources should retain their declarations.");
        Require(nativeEvents.Single(entry => entry.Name == expected[1]).Sources.Single().Declaration
            == "RE::Events::Ready::GetEventSource", "Static event source accessors should be listed.");
        Require(nativeEvents.Single(entry => entry.Name == expected[2]).Sources.Count == 0,
            "A sink base does not prove that a source declaration exists.");
        Require(nativeEvents.Single(entry => entry.Name == "RE::Events::Typed<int>").Sources.Single().Declaration
            == "RE::Host::Global", "Global event sources must retain the concrete payload specialization.");
        Require(nativeEvents.Single(entry => entry.Name == "RE::Events::Value").Sources.Single().Declaration
            == "RE::Host::valueField", "Value event sources should be listed.");

        var sdkEvents = SdkEventInventory.Read();
        var death = sdkEvents.Single(entry => entry.Name == ActorDiedEvent.EventName);
        Require(death.Type == typeof(ActorDiedEvent).FullName && death.NativeType == "RE::TESDeathEvent",
            "SDK events must use the declared channel name, type and explicit native association.");
        Require(sdkEvents.All(entry => entry.Name != "threading.execute")
            && sdkEvents.Single(entry => entry.Name == "game.runtime.loaded").NativeType is null,
            "Internal SDK events and inferred native associations must not appear.");

        var output = Path.Combine(root, "build/api/self-test/events.md");
        var events = new ApiEvents(nativeEvents, sdkEvents);
        MarkdownWriter.Write(methods, output, "../headers/", events);
        var original = File.ReadAllText(output);
        Require(original.Contains("<summary><code>RE/EventFixture.h</code></summary>\n\n## ", StringComparison.Ordinal)
            && original.Contains("### `RE::Host`\n\n- [ ]", StringComparison.Ordinal),
            "Methods must be visible as soon as the header is expanded.");
        Require(original.Contains($"<summary>Candidates ({nativeEvents.Count})</summary>\n\n- [ ]", StringComparison.Ordinal)
            && original.Contains($"<summary>Event contracts ({sdkEvents.Count})</summary>\n\n|", StringComparison.Ordinal),
            "Both event lists must be collapsible and their Markdown must be separated from the HTML tags.");
        var timestamp = File.GetLastWriteTimeUtc(output);
        MarkdownWriter.Write(methods, output, "../headers/", events);
        Require(File.ReadAllText(output) == original && File.GetLastWriteTimeUtc(output) == timestamp,
            "Unchanged event documentation must not rewrite the Markdown file.");

        var uncheckedEvent = $"- [ ] `{menu.Name}`";
        var checkedEvent = $"- [x] `{menu.Name}`";
        Require(original.Contains(uncheckedEvent, StringComparison.Ordinal), "The event checklist entry is missing.");
        const string uncheckedMethod = "- [ ] `Access`";
        const string checkedMethod = "- [x] `Access`";
        var marked = original.Replace(uncheckedEvent, checkedEvent, StringComparison.Ordinal)
            .Replace(uncheckedMethod, checkedMethod, StringComparison.Ordinal);
        var expanded = string.Join('\n', marked.Split('\n')
            .Where(line => line != "<details>" && line != "</details>" && !line.StartsWith("<summary>", StringComparison.Ordinal)));
        File.WriteAllText(output, expanded);
        try
        {
            MarkdownWriter.Write(methods, output, "../different-headers/", events);
            var regenerated = File.ReadAllText(output);
            Require(regenerated.Contains(checkedEvent, StringComparison.Ordinal)
                && regenerated.Contains(checkedMethod, StringComparison.Ordinal)
                && regenerated.Contains("<details>", StringComparison.Ordinal),
                "Method and event marks must survive adding collapsible sections and changing header links.");
        }
        finally
        {
            File.WriteAllText(output, original);
        }
        Console.WriteLine("Event generator tests passed.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
