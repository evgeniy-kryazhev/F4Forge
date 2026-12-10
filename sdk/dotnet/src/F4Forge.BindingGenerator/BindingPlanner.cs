using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace F4Forge.GeneratorApi;

internal sealed record BindingPolicies(bool DiscoverForms, bool DiscoverSingletons, bool DiscoverStaticMethods,
    bool DiscoverFreeFunctions, bool DiscoverEvents, string[] AdditionalFormReceivers);
internal sealed record MethodOverride(string? Signature = null, string? Sdk = null,
    string? Route = null, string[]? ParameterNames = null, string? Module = null, string? Kind = null);
internal sealed record EventOverride(string? Source = null, string? Sdk = null, string? Route = null,
    string? Module = null, bool AutoAttach = false);
internal sealed record BindingOverrides(Dictionary<string, MethodOverride> Methods,
    Dictionary<string, EventOverride> Events, Dictionary<string, string> ExcludedMethods,
    Dictionary<string, string> ExcludedEvents, Dictionary<string, string> ExcludedScopes);
internal sealed record MethodClassification(ApiMethod Declaration, string Status, string Reason);
internal sealed record EventClassification(NativeApiEvent Declaration, string Status, string Reason);
internal sealed record BindingPlan(BindingManifest Manifest, MethodClassification[] Methods, EventClassification[] Events);

internal static class BindingPlanner
{
    private static readonly Regex Signature = new(
        @"\A(?:(?<kind>virtual|static) )?(?<result>.+?) ?\((?<args>[^()]*)\)(?<const> const)?(?<noexcept> noexcept)?\z",
        RegexOptions.CultureInvariant);
    private static readonly Regex NativeName = new(@"\A[A-Za-z_][A-Za-z0-9_]*\z", RegexOptions.CultureInvariant);
    private static readonly Regex QualifiedName = new(@"\ARE(?:::[A-Za-z_][A-Za-z0-9_]*)*\z",
        RegexOptions.CultureInvariant);

    internal static BindingPlan Create(IReadOnlyList<ApiMethod> methods, IReadOnlyList<NativeApiEvent> events,
        IReadOnlyDictionary<string, string> types, BindingPolicies policies, BindingOverrides overrides,
        IReadOnlyCollection<string> nativeForms, IReadOnlyCollection<string> freeScopes)
    {
        var forms = nativeForms.Concat(policies.AdditionalFormReceivers).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal).ToArray();
        var groups = methods.ToLookup(Key, StringComparer.Ordinal);
        var eventGroups = events.ToLookup(entry => entry.Name, StringComparer.Ordinal);
        var singletons = methods.Where(IsSingleton).GroupBy(method => method.Scope, StringComparer.Ordinal)
            .Where(group => group.Count() == 1).Select(group => group.Key).ToHashSet(StringComparer.Ordinal);
        var methodOverrides = new Dictionary<ApiMethod, MethodOverride>();
        foreach (var (key, customization) in overrides.Methods)
        {
            var matches = groups[key].Where(method =>
                customization.Signature is null || customization.Signature == method.Signature).ToArray();
            if (matches.Length != 1)
                throw new InvalidOperationException($"Missing or ambiguous method override: {key}");
            methodOverrides.Add(matches[0], customization);
        }

        var operations = new List<BindingOperation>();
        var classifications = new List<MethodClassification>();
        foreach (var method in methods)
        {
            var key = Key(method);
            if (overrides.ExcludedMethods.TryGetValue(key, out var reason) ||
                overrides.ExcludedScopes.TryGetValue(method.Scope, out reason))
            {
                classifications.Add(new(method, "excluded", reason));
                continue;
            }

            if (!TrySignature(method, forms, types, out var result, out var args, out var isConst,
                    out _, out var isStatic))
            {
                classifications.Add(new(method, "unsupported", ExplainSignature(method, forms, types)));
                continue;
            }

            string? policy = null;
            if (isStatic && policies.DiscoverStaticMethods ||
                !isStatic && freeScopes.Contains(method.Scope) && policies.DiscoverFreeFunctions)
                policy = "game-world-function";
            else if (!isStatic && policies.DiscoverForms && forms.Contains(method.Scope))
                policy = "game-world-form";
            else if (!isStatic && policies.DiscoverSingletons && singletons.Contains(method.Scope))
                policy = "game-world-singleton";

            if (policy is null)
            {
                classifications.Add(new(method, "unsupported", "No supported receiver or function lifetime strategy."));
                continue;
            }

            methodOverrides.TryGetValue(method, out var customization);
            var parameterNames = customization?.ParameterNames ??
                Enumerable.Range(1, args.Length).Select(index => $"Arg{index}").ToArray();
            if (parameterNames.Length != args.Length)
                throw new InvalidOperationException($"Parameter count differs from native declaration: {key}");

            var identity = method.Scope + "::" + method.Name + "|" + method.Signature;
            var suffix = Hash(identity);
            var scopeName = Clean(method.Scope.Replace("RE::", "", StringComparison.Ordinal));
            var methodName = Clean(method.Name);
            // Exact signature hashes keep overloads and routes stable even when
            // new overloads are added. High-level aliases are optional overrides.
            var sdk = customization?.Sdk ?? scopeName + methodName + suffix;
            var route = customization?.Route ?? "native." + SnakeCase(scopeName) + "." +
                SnakeCase(methodName) + "." + "s" + suffix.ToLowerInvariant();
            var module = customization?.Module ?? "Native";
            // Without semantic evidence even a const method is a command.
            var kind = customization?.Kind ?? "command";
            operations.Add(new(method.Header, method.Scope, method.Name, method.Signature,
                module, sdk, route, kind, result,
                args.Select((type, index) => new BindingParameter(parameterNames[index], type)).ToArray(),
                isConst, policy));
            classifications.Add(new(method, "generated", "Automatically matched wire types and receiver policy; runtime semantics unverified."));
        }

        foreach (var method in methodOverrides.Keys)
        {
            if (!operations.Any(operation => operation.Header == method.Header && operation.Scope == method.Scope &&
                operation.Name == method.Name && operation.Signature == method.Signature))
                throw new InvalidOperationException($"Method override cannot be emitted: {Key(method)}");
        }

        var signals = new List<BindingEvent>();
        var eventClassifications = new List<EventClassification>();
        foreach (var entry in events)
        {
            if (overrides.ExcludedEvents.TryGetValue(entry.Name, out var reason))
            {
                eventClassifications.Add(new(entry, "excluded", reason));
                continue;
            }
            overrides.Events.TryGetValue(entry.Name, out var customization);
            var sources = StaticSources(entry, methods).Where(source =>
                customization?.Source is null || source == customization.Source).ToArray();
            if (!policies.DiscoverEvents || sources.Length != 1 ||
                !QualifiedName.IsMatch(entry.Name) || eventGroups[entry.Name].Count() != 1)
            {
                eventClassifications.Add(new(entry, "unsupported",
                    sources.Length > 1 ? "Ambiguous native event source." : "No unique supported static event source."));
                continue;
            }
            var stem = Clean(entry.Name.Replace("RE::", "", StringComparison.Ordinal));
            var suffix = Hash(entry.Name);
            signals.Add(new(entry.Name, entry.Header, sources[0],
                customization?.Route ?? "native.events." + SnakeCase(stem) + ".s" + suffix.ToLowerInvariant(),
                customization?.AutoAttach == true ? "generated-signal" : "generated-lazy-signal",
                customization?.Module ?? "Native", customization?.Sdk ?? stem + suffix));
            eventClassifications.Add(new(entry, "generated-signal", "Static source discovered; copied signal only, payload mapping not implemented."));
        }
        foreach (var key in overrides.Events.Keys)
        {
            if (!signals.Any(signal => signal.Name == key))
                throw new InvalidOperationException($"Event override cannot be emitted: {key}");
        }

        return new BindingPlan(new BindingManifest(
            operations.OrderBy(entry => entry.Scope, StringComparer.Ordinal)
                .ThenBy(entry => entry.Name, StringComparer.Ordinal).ThenBy(entry => entry.Signature, StringComparer.Ordinal)
                .ThenBy(entry => entry.Header, StringComparer.Ordinal).ToArray(),
            signals.OrderBy(entry => entry.Name, StringComparer.Ordinal).ToArray(), forms),
            classifications.ToArray(), eventClassifications.ToArray());
    }

    private static string ExplainSignature(ApiMethod method, IReadOnlyCollection<string> forms,
        IReadOnlyDictionary<string, string> types)
    {
        var match = Signature.Match(method.Signature);
        if (!match.Success || method.Signature.StartsWith("template:", StringComparison.Ordinal) ||
            !QualifiedName.IsMatch(method.Scope) || !NativeName.IsMatch(method.Name))
            return "Callable requires template, operator, qualifier or namespace-specific support.";
        var result = match.Groups["result"].Value;
        var args = match.Groups["args"].Value;
        var missing = new List<string>();
        if (BindingTypes.Map(result, forms, result: true, types) is null)
            missing.Add("result: " + result);
        if (args.Length != 0)
        {
            foreach (var argument in args.Split(", ", StringSplitOptions.None))
                if (BindingTypes.Map(argument, forms, result: false, types) is null)
                    missing.Add("argument: " + argument);
        }
        return missing.Count == 0 ? "Unsupported callable declaration." :
            "Missing wire/lifetime mapping for " + string.Join("; ", missing);
    }

    internal static bool TrySignature(ApiMethod method, IReadOnlyCollection<string> forms,
        IReadOnlyDictionary<string, string> types, out string result, out string[] arguments,
        out bool isConst, out bool isNoexcept, out bool isStatic)
    {
        var match = Signature.Match(method.Signature);
        result = match.Groups["result"].Value;
        var raw = match.Groups["args"].Value;
        arguments = raw.Length == 0 ? [] : raw.Split(", ", StringSplitOptions.None);
        isConst = match.Groups["const"].Success;
        isNoexcept = match.Groups["noexcept"].Success;
        isStatic = match.Groups["kind"].Value == "static";
        return match.Success && !method.Signature.StartsWith("template:", StringComparison.Ordinal) &&
            QualifiedName.IsMatch(method.Scope) && NativeName.IsMatch(method.Name) &&
            BindingTypes.Map(result, forms, result: true, types) is not null &&
            arguments.All(argument => BindingTypes.Map(argument, forms, result: false, types) is not null);
    }

    internal static string Key(ApiMethod method) => method.Scope + "::" + method.Name;

    private static bool IsSingleton(ApiMethod method)
    {
        var name = method.Scope.Split("::", StringSplitOptions.None).Last();
        return QualifiedName.IsMatch(method.Scope) && method.Name == "GetSingleton" &&
            (method.Signature == $"static {name} *()" || method.Signature == $"static {name} *() noexcept" ||
                method.Signature == $"static {name} &()" || method.Signature == $"static {name} &() noexcept");
    }

    internal static string[] StaticSources(NativeApiEvent entry, IReadOnlyList<ApiMethod> methods)
    {
        return entry.Sources.Where(source => QualifiedName.IsMatch(source.Declaration) && methods.Any(method =>
                Key(method) == source.Declaration && method.Header == source.Header &&
                method.Signature.StartsWith("static BSTEventSource<", StringComparison.Ordinal) &&
                method.Signature.EndsWith(" *()", StringComparison.Ordinal)))
            .Select(source => source.Declaration).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal).ToArray();
    }

    internal static string[] ReadFormReceivers(string header)
    {
        var forms = Regex.Matches(header, @"^\s*F4SE_FORMUTIL\(([A-Za-z_][A-Za-z0-9_:]*)\);", RegexOptions.Multiline)
            .Select(match => "RE::" + match.Groups[1].Value).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal).ToArray();
        if (forms.Length == 0)
            throw new InvalidOperationException("CommonLibF4 form resolver inventory was not found.");
        return forms;
    }

    private static string Clean(string name)
    {
        var value = Regex.Replace(name, "[^A-Za-z0-9]", "");
        if (value.Length == 0) return "Global";
        if (char.IsDigit(value[0])) value = "Native" + value;
        return char.ToUpperInvariant(value[0]) + value[1..];
    }

    private static string Hash(string value)
    {
        // Stable, non-cryptographic declaration identifier. Duplicate routes
        // are rejected by the emitter rather than silently colliding.
        var hash = 14695981039346656037UL;
        foreach (var octet in Encoding.UTF8.GetBytes(value))
            hash = unchecked((hash ^ octet) * 1099511628211UL);
        return hash.ToString("X16", CultureInfo.InvariantCulture);
    }

    private static string SnakeCase(string name) =>
        Regex.Replace(Regex.Replace(name, "([A-Z]+)([A-Z][a-z])", "$1_$2"), "([a-z0-9])([A-Z])", "$1_$2")
            .ToLowerInvariant();
}
