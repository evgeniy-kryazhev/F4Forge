using System.Text;

namespace F4Forge.GeneratorApi;

internal sealed record ApiEvents(IReadOnlyList<NativeApiEvent> NativeEvents, IReadOnlyList<SdkApiEvent> SdkEvents);

internal static class EventMarkdown
{
    internal const string NativeHeading = "## CommonLibF4 event candidates";
    private const string CheckedPrefix = "- [x] `";

    internal static void Append(StringBuilder document, ApiEvents events, string previous, string headerLinkPrefix)
    {
        var checkedEvents = ReadCheckedEvents(previous);
        document.AppendLine();
        document.AppendLine(NativeHeading);
        document.AppendLine();
        document.AppendLine("Payload types discovered through `BSTEventSource<T>`, `BSTGlobalEvent::EventSource<T>`, `BSTValueEventSource<T>`,");
        document.AppendLine("or `BSTEventSink<T>` base classes visible through `RE/Fallout.h`. Payload headers may contain only a forward declaration.");
        document.AppendLine("Source declarations are listed where found; a declaration does not guarantee that a source can be subscribed to at runtime.");
        document.AppendLine("Check an event when it is implemented. Regeneration preserves marks by qualified payload name.");
        document.AppendLine();
        document.AppendLine("<details>");
        document.AppendLine($"<summary>Candidates ({events.NativeEvents.Count})</summary>");
        document.AppendLine();
        foreach (var entry in events.NativeEvents)
        {
            var check = checkedEvents.Contains(entry.Name) ? "x" : " ";
            document.AppendLine($"- [{check}] `{entry.Name}` — {HeaderLink(entry.Header, headerLinkPrefix)}");
            foreach (var source in entry.Sources)
            {
                document.AppendLine($"  - Source: `{source.Declaration}` — {HeaderLink(source.Header, headerLinkPrefix)}");
            }
        }
        document.AppendLine();
        document.AppendLine("</details>");

        document.AppendLine();
        document.AppendLine("## SDK events");
        document.AppendLine();
        document.AppendLine("Public `IGameEvent` contracts in `F4Forge.Net`, sorted by channel name. Native payloads are listed only for explicit associations.");
        document.AppendLine();
        document.AppendLine("<details>");
        document.AppendLine($"<summary>Event contracts ({events.SdkEvents.Count})</summary>");
        document.AppendLine();
        document.AppendLine("| Channel name | C# type | Native payload |");
        document.AppendLine("| --- | --- | --- |");
        foreach (var entry in events.SdkEvents)
        {
            var native = entry.NativeType is null ? "—" : $"`{entry.NativeType}`";
            document.AppendLine($"| `{entry.Name}` | `{entry.Type}` | {native} |");
        }
        document.AppendLine();
        document.AppendLine("</details>");
    }

    private static string HeaderLink(string header, string prefix) => $"[`RE/{header}`]({prefix}{header})";

    private static HashSet<string> ReadCheckedEvents(string previous)
    {
        var events = new HashSet<string>(StringComparer.Ordinal);
        var inNativeEvents = false;
        foreach (var rawLine in previous.Split('\n'))
        {
            var line = rawLine.TrimEnd();
            if (line.StartsWith("## ", StringComparison.Ordinal))
            {
                inNativeEvents = line == NativeHeading;
            }
            if (inNativeEvents && line.StartsWith(CheckedPrefix, StringComparison.OrdinalIgnoreCase))
            {
                var end = line.IndexOf('`', CheckedPrefix.Length);
                if (end >= 0)
                {
                    events.Add(line[CheckedPrefix.Length..end]);
                }
            }
        }
        return events;
    }
}
