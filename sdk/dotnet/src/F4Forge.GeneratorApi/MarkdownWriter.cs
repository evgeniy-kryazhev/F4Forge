using System.Net;
using System.Text;

namespace F4Forge.GeneratorApi;

internal static class MarkdownWriter
{
    internal static void Write(IReadOnlyList<ApiMethod> methods, string outputPath, string headerLinkPrefix,
        ApiEvents? events = null)
    {
        var previous = File.Exists(outputPath) ? File.ReadAllText(outputPath) : "";
        var checkedMethods = ReadCheckedMethods(previous);
        var document = new StringBuilder();
        document.AppendLine("# API");
        document.AppendLine();
        document.AppendLine("CommonLibF4 public methods and namespace functions visible through `RE/Fallout.h`.");
        document.AppendLine("This is a manual implementation checklist for F4Forge.");
        document.AppendLine("Check an entry when it is implemented; regenerating preserves checked entries with the same signature.");
        document.AppendLine("An unchecked entry has not been marked as implemented.");
        document.AppendLine("Expand a header to see its methods.");
        document.AppendLine();
        document.AppendLine($"Declarations: {methods.Count}.");
        if (events is not null)
        {
            document.AppendLine();
            document.AppendLine("Events: [CommonLibF4 event candidates](#commonlibf4-event-candidates) · [SDK events](#sdk-events).");
        }

        foreach (var header in methods.GroupBy(method => method.Header))
        {
            var headerName = $"RE/{header.Key}";
            document.AppendLine();
            document.AppendLine("<details>");
            document.AppendLine($"<summary><code>{WebUtility.HtmlEncode(headerName)}</code></summary>");
            document.AppendLine();
            document.AppendLine($"## [`{headerName}`]({headerLinkPrefix}{header.Key})");
            foreach (var scope in header.GroupBy(method => method.Scope))
            {
                var heading = scope.Key.Length == 0 ? "Global namespace" : $"`{scope.Key}`";
                document.AppendLine();
                document.AppendLine($"### {heading}");
                document.AppendLine();
                foreach (var method in scope)
                {
                    var entry = $"`{method.Name}` — `{method.Signature}`";
                    var check = checkedMethods.Contains((heading, entry)) ? "x" : " ";
                    document.AppendLine($"- [{check}] {entry}");
                }
            }
            document.AppendLine();
            document.AppendLine("</details>");
        }

        if (events is not null)
        {
            EventMarkdown.Append(document, events, previous, headerLinkPrefix);
        }

        var content = document.ToString().Replace("\r\n", "\n", StringComparison.Ordinal);
        if (previous == content)
        {
            return;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(outputPath)!);
        var temporaryPath = $"{outputPath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporaryPath, content, new UTF8Encoding(false));
            File.Move(temporaryPath, outputPath, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private static HashSet<(string Scope, string Entry)> ReadCheckedMethods(string document)
    {
        var methods = new HashSet<(string Scope, string Entry)>();
        var scope = "";
        foreach (var line in document.Split('\n'))
        {
            if (line.TrimEnd() == EventMarkdown.NativeHeading)
            {
                break;
            }
            if (line.StartsWith("### ", StringComparison.Ordinal))
            {
                scope = line[4..].TrimEnd();
            }
            else if (line.StartsWith("- [x] ", StringComparison.OrdinalIgnoreCase))
            {
                methods.Add((scope, line[6..].TrimEnd()));
            }
        }
        return methods;
    }
}
