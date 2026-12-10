using System.Text.RegularExpressions;

namespace F4Forge.GeneratorApi;

internal sealed record ReceiverPolicy(string Module, string RoutePrefix, string SdkPrefix, string Policy,
    string[] Queries, string[] Commands);
internal sealed record EventPolicy(string Module, string Sdk, string Route, string Implementation);
internal sealed record BindingPolicies(Dictionary<string, ReceiverPolicy> Receivers,
    Dictionary<string, EventPolicy> Events);
internal sealed record MethodOverride(string? Signature = null, string? Sdk = null,
    string? Route = null, string[]? ParameterNames = null);
internal sealed record BindingOverrides(Dictionary<string, MethodOverride> Methods,
    Dictionary<string, string> EventSources, Dictionary<string, string> ExcludedMethods,
    Dictionary<string, string> ExcludedEvents);
internal sealed record MethodClassification(ApiMethod Declaration, string Status, string Reason);
internal sealed record EventClassification(NativeApiEvent Declaration, string Status, string Reason);
internal sealed record BindingPlan(BindingManifest Manifest, MethodClassification[] Methods, EventClassification[] Events);

internal static class BindingPlanner
{
    private static readonly Regex ScalarSignature = new(
        @"\A(?:virtual )?(?<result>[A-Za-z_][A-Za-z0-9_:]*) \((?<args>[^()]*)\)(?<const> const)?\z",
        RegexOptions.CultureInvariant);
    private static readonly Regex PascalName = new(@"\A[A-Z][A-Za-z0-9]*\z", RegexOptions.CultureInvariant);

    internal static BindingPlan Create(IReadOnlyList<ApiMethod> methods, IReadOnlyList<NativeApiEvent> events,
        IReadOnlyDictionary<string, string> types, BindingPolicies policies, BindingOverrides overrides)
    {
        var approvals = new Dictionary<string, (ReceiverPolicy Policy, string Kind)>(StringComparer.Ordinal);
        foreach (var (scope, policy) in policies.Receivers)
        {
            foreach (var name in policy.Queries)
            {
                AddApproval(scope, name, policy, "query");
            }
            foreach (var name in policy.Commands)
            {
                AddApproval(scope, name, policy, "command");
            }
        }

        void AddApproval(string scope, string name, ReceiverPolicy policy, string kind)
        {
            var key = scope + "::" + name;
            if (!approvals.TryAdd(key, (policy, kind)) || overrides.ExcludedMethods.ContainsKey(key))
            {
                throw new InvalidOperationException($"Duplicate or excluded approval: {key}");
            }
        }

        var methodGroups = methods.ToLookup(Key, StringComparer.Ordinal);
        var eventGroups = events.ToLookup(entry => entry.Name, StringComparer.Ordinal);
        foreach (var key in overrides.Methods.Keys)
        {
            if (!approvals.ContainsKey(key))
            {
                throw new InvalidOperationException($"Method override has no approval: {key}");
            }
        }
        foreach (var key in overrides.EventSources.Keys)
        {
            if (!policies.Events.ContainsKey(key))
            {
                throw new InvalidOperationException($"Event source override has no approval: {key}");
            }
        }
        foreach (var (key, reason) in overrides.ExcludedMethods)
        {
            if (!methodGroups.Contains(key) || string.IsNullOrWhiteSpace(reason))
            {
                throw new InvalidOperationException($"Invalid or stale method exclusion: {key}");
            }
        }
        foreach (var (key, reason) in overrides.ExcludedEvents)
        {
            if (!eventGroups.Contains(key) || string.IsNullOrWhiteSpace(reason) || policies.Events.ContainsKey(key))
            {
                throw new InvalidOperationException($"Invalid, stale or approved event exclusion: {key}");
            }
        }

        var selected = new Dictionary<ApiMethod, BindingOperation>();
        foreach (var (key, approval) in approvals.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            overrides.Methods.TryGetValue(key, out var customization);
            var matches = methodGroups[key].Where(method =>
                customization?.Signature is null || method.Signature == customization.Signature).ToArray();
            // Never silently select a different overload after a header update.
            if (matches.Length != 1)
            {
                throw new InvalidOperationException($"Approved method is missing or ambiguous: {key}. Select an exact signature in overrides.json.");
            }
            var method = matches[0];
            if (!TrySignature(method, types, out var result, out var arguments, out var isConst))
            {
                throw new InvalidOperationException($"Approved method requires an unsupported type or policy: {key} {method.Signature}");
            }
            var parameterNames = customization?.ParameterNames ??
                Enumerable.Range(1, arguments.Length).Select(index => $"Arg{index}").ToArray();
            if (parameterNames.Length != arguments.Length)
            {
                throw new InvalidOperationException($"Parameter name count differs from native declaration: {key}");
            }
            var policy = approval.Policy;
            var sdkName = customization?.Sdk ?? SdkName(method.Name, policy.SdkPrefix);
            var route = customization?.Route ?? policy.RoutePrefix + "." + SnakeCase(method.Name);
            selected.Add(method, new BindingOperation(method.Header, method.Scope, method.Name, method.Signature,
                policy.Module, sdkName, route, approval.Kind, result,
                arguments.Select((type, index) => new BindingParameter(parameterNames[index], type)).ToArray(),
                isConst, policy.Policy));
        }

        var selectedEvents = new Dictionary<NativeApiEvent, BindingEvent>();
        foreach (var (name, policy) in policies.Events.OrderBy(entry => entry.Key, StringComparer.Ordinal))
        {
            var candidates = eventGroups[name].ToArray();
            if (candidates.Length != 1)
            {
                throw new InvalidOperationException($"Approved event is missing or ambiguous: {name}");
            }
            var entry = candidates[0];
            overrides.EventSources.TryGetValue(name, out var sourceOverride);
            var sources = StaticSources(entry, methods).Where(source =>
                sourceOverride is null || source == sourceOverride).ToArray();
            if (sources.Length != 1 || policy.Implementation != "generated-signal")
            {
                throw new InvalidOperationException($"Approved event needs one supported static source: {name}");
            }
            selectedEvents.Add(entry, new BindingEvent(entry.Name, entry.Header, sources[0], policy.Route,
                policy.Implementation, policy.Module, policy.Sdk));
        }

        var classifications = methods.Select(method =>
        {
            if (selected.ContainsKey(method))
                return new MethodClassification(method, "generated", "Explicitly approved scalar form operation.");
            if (overrides.ExcludedMethods.TryGetValue(Key(method), out var reason))
                return new MethodClassification(method, "excluded", reason);
            if (!policies.Receivers.ContainsKey(method.Scope))
                return new MethodClassification(method, "unsupported", "No receiver policy.");
            if (!TrySignature(method, types, out _, out _, out _))
                return new MethodClassification(method, "unsupported", "Signature needs an explicit adapter or additional codec.");
            return new MethodClassification(method, "unreviewed", "Compatible scalar signature; explicit semantic approval required.");
        }).ToArray();

        var eventClassifications = events.Select(entry =>
        {
            if (selectedEvents.ContainsKey(entry))
                return new EventClassification(entry, "generated-signal", "Explicitly approved static-source signal.");
            if (overrides.ExcludedEvents.TryGetValue(entry.Name, out var reason))
                return new EventClassification(entry, "excluded", reason);
            var sources = StaticSources(entry, methods);
            return sources.Length > 0
                ? new EventClassification(entry, "unreviewed", "Static source discovered; lifetime and payload require approval.")
                : new EventClassification(entry, "unsupported", "No supported static source; explicit adapter required.");
        }).ToArray();

        return new BindingPlan(new BindingManifest(
            selected.Values.OrderBy(entry => entry.Scope, StringComparer.Ordinal)
                .ThenBy(entry => entry.Name, StringComparer.Ordinal).ThenBy(entry => entry.Signature, StringComparer.Ordinal).ToArray(),
            selectedEvents.Values.OrderBy(entry => entry.Name, StringComparer.Ordinal).ToArray()),
            classifications, eventClassifications);
    }

    private static string Key(ApiMethod method) => method.Scope + "::" + method.Name;

    private static bool TrySignature(ApiMethod method, IReadOnlyDictionary<string, string> types,
        out string result, out string[] arguments, out bool isConst)
    {
        var match = ScalarSignature.Match(method.Signature);
        result = match.Groups["result"].Value;
        var raw = match.Groups["args"].Value;
        arguments = raw.Length == 0 ? [] : raw.Split(", ", StringSplitOptions.None);
        isConst = match.Groups["const"].Success;
        return match.Success && PascalName.IsMatch(method.Name) && types.ContainsKey(result) &&
            arguments.All(types.ContainsKey);
    }

    private static string[] StaticSources(NativeApiEvent entry, IReadOnlyList<ApiMethod> methods)
    {
        return entry.Sources.Where(source => methods.Any(method =>
                Key(method) == source.Declaration && method.Header == source.Header &&
                method.Signature.StartsWith("static BSTEventSource<", StringComparison.Ordinal) &&
                method.Signature.EndsWith(" *()", StringComparison.Ordinal)))
            .Select(source => source.Declaration).Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal).ToArray();
    }

    private static string SdkName(string name, string prefix)
    {
        if (prefix.Length == 0)
            return name;
        foreach (var verb in new[] { "Get", "Set", "Is", "Has", "Can" })
        {
            if (name.StartsWith(verb, StringComparison.Ordinal) && name.Length > verb.Length)
                return verb + prefix + name[verb.Length..];
        }
        return prefix + name;
    }

    private static string SnakeCase(string name) =>
        Regex.Replace(Regex.Replace(name, "([A-Z]+)([A-Z][a-z])", "$1_$2"), "([a-z0-9])([A-Z])", "$1_$2")
            .ToLowerInvariant();
}
