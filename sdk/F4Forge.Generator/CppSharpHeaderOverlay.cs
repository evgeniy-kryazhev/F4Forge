using System.Text.Json;
using CppSharp.Parser;

namespace F4Forge.Generator;

internal sealed class CppSharpHeaderOverlay : IDisposable
{
    private DirectoryInfo? temporaryDirectory;

    public void Configure(ParserOptions options, IEnumerable<string> includeDirectories)
    {
        var files = new List<Dictionary<string, string>>();
        foreach (var include in includeDirectories.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var uiHeader = Path.Combine(include, "DearModdingUI/UI.h");
            if (File.Exists(uiHeader))
            {
                // Thread-local pointers are zero-initialized even without an initializer.
                // The explicit null initializer crashes CppSharp's APValue printer.
                AddHeader(uiHeader, text => ReplaceRequired(text, "Context* currentContext{};", "Context* currentContext;"));
            }
            if (!File.Exists(Path.Combine(include, "RE/Fallout.h")))
            {
                continue;
            }
            AddHeader(Path.Combine(include, "RE/B/BSStringT.h"), text =>
            {
                // Name the dependent base through an alias so CppSharp can visit the template.
                const string declaration = "template <\n\t\tclass CharT,";
                const string alias = "template <template <class, std::uint16_t> class Policy, class C, std::uint16_t Size>\n" +
                    "\tusing F4ForgeStringPolicyBase = Policy<C, Size>;\n\n\t";
                return ReplaceRequired(ReplaceRequired(text, declaration, alias + declaration),
                    "public Allocator<CharT, N>", "public F4ForgeStringPolicyBase<Allocator, CharT, N>");
            });
            AddHeader(Path.Combine(include, "RE/B/BSScriptUtil.h"), text =>
            {
                // These open templates have no bridge instantiations. Deduction of their
                // class-type NTTPs otherwise crashes the native CppSharp 1.2 visitor.
                text = ReplaceRequired(text, "REX::TStaticString Object,", "auto Object,");
                text = ReplaceRequired(text, "REX::TStaticString Structure>", "auto Structure>");
                text = ReplaceRequired(text, "template <REX::TStaticString O, REX::TStaticString S>", "template <auto O, auto S>");
                return ReplaceRequired(text, "static constexpr REX::TStaticString _full",
                    "static constexpr decltype(detail::make_structure_tag(Object, Structure)) _full");
            });
        }
        if (temporaryDirectory is null)
        {
            return;
        }
        var overlay = new Dictionary<string, object>
        {
            ["version"] = 0,
            ["use-external-names"] = false,
            ["roots"] = files,
        };
        var overlayFile = Path.Combine(temporaryDirectory.FullName, "headers.json");
        File.WriteAllText(overlayFile, JsonSerializer.Serialize(overlay));
        options.AddArguments("-ivfsoverlay");
        options.AddArguments(overlayFile);

        void AddHeader(string original, Func<string, string> adapt)
        {
            temporaryDirectory ??= Directory.CreateTempSubdirectory("F4Forge-CppSharp-");
            var copy = Path.Combine(temporaryDirectory.FullName, Path.GetFileName(original));
            var contents = File.ReadAllText(original).ReplaceLineEndings("\n");
            File.WriteAllText(copy, adapt(contents));
            files.Add(new Dictionary<string, string>
            {
                ["type"] = "file",
                ["name"] = Path.GetFullPath(original).Replace('\\', '/'),
                ["external-contents"] = copy.Replace('\\', '/'),
            });
        }
    }

    private static string ReplaceRequired(string text, string original, string replacement)
    {
        if (!text.Contains(original, StringComparison.Ordinal))
        {
            throw new InvalidDataException($"The pinned library headers changed. Recheck the CppSharp workaround for '{original}'.");
        }
        return text.Replace(original, replacement, StringComparison.Ordinal);
    }

    public void Dispose()
    {
        temporaryDirectory?.Delete(recursive: true);
    }
}
