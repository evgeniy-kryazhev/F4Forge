using System.Text.Json;

namespace F4Forge.GeneratorApi;

internal static class BindingPlannerTests
{
    internal static void Run(string root, IReadOnlyDictionary<string, string> types)
    {
        var fixture = Path.Combine(root, "sdk/dotnet/src/F4Forge.BindingGenerator/fixtures");
        var (methods, events, freeScopes) = BindingAstReader.Read(Path.Combine(fixture, "BindingFixture.h"),
            ["-x", "c++", "-std=c++23", "--target=x86_64-pc-windows-msvc"], fixture);

        var policies = new BindingPolicies(true, true, true, true, true, []);
        var forms = BindingPlanner.ReadFormReceivers("F4SE_FORMUTIL(Actor);\nF4SE_FORMUTIL(Actor);");
        Require(forms.SequenceEqual(["RE::Actor"]), "Form inventory discovery was not deterministic.");
        var overrides = new BindingOverrides(new()
        {
            ["RE::Actor::GetReady"] = new(Sdk: "GetActorReady", Route: "actors.get_ready",
                Module: "Actors", Kind: "query"),
            ["RE::Actor::SetReady"] = new(Signature: "bool (bool)", ParameterNames: ["Ready"])
        }, new()
        {
            ["RE::TerminalHacked::Event"] = new(AutoAttach: true)
        }, new()
        {
            ["RE::Actor::Internal"] = "Internal engine operation."
        }, new()
        {
            ["RE::ExcludedEvent"] = "Not exposed."
        }, new());

        BindingPlan Plan(BindingOverrides rules) =>
            BindingPlanner.Create(methods, events, types, policies, rules, forms, freeScopes);

        var plan = Plan(overrides);
        var query = plan.Manifest.Operations.Single(operation => operation.Kind == "query");
        Require(query.Signature == "bool () const" && query.IsConst && query.Sdk == "GetActorReady",
            "High-level alias was not preserved.");

        var overloads = plan.Manifest.Operations.Where(operation => operation.Name == "SetReady").ToArray();
        Require(overloads.Length == 2 && overloads.Select(operation => operation.Route).Distinct().Count() == 2 &&
            overloads.Select(operation => operation.Sdk).Distinct().Count() == 2 &&
            overloads.Single(operation => operation.Signature == "bool (bool)").Parameters.Single().Name == "Ready",
            "All supported overloads must be emitted with independent routes.");

        Require(plan.Manifest.Operations.Single(operation => operation.Name == "HasFlag").Module == "Native",
            "An unlisted method with a supported receiver must be emitted automatically.");
        Require(plan.Manifest.Operations.Single(operation => operation.Name == "Global").Policy == "game-world-function" &&
            plan.Manifest.Operations.Single(operation => operation.Name == "IsReady").Policy == "game-world-function" &&
            plan.Manifest.Operations.Single(operation => operation.Name == "Test").Policy == "game-world-singleton",
            "Static, namespace and singleton discovery failed.");
        Require(plan.Manifest.Operations.Single(operation => operation.Name == "GetOther").Result == "Actor *" &&
            plan.Manifest.Operations.Single(operation => operation.Name == "SetOther").Parameters.Single().Type == "const Actor &" &&
            plan.Manifest.Operations.Single(operation => operation.Name == "SetCount").Signature.EndsWith(" noexcept", StringComparison.Ordinal),
            "Form identities, void and noexcept signatures were not discovered.");

        Require(plan.Methods.Single(entry => entry.Declaration.Name == "GetUnsafe").Status == "unsupported" &&
            plan.Methods.Single(entry => entry.Declaration.Name == "Internal").Status == "excluded",
            "Unsupported pointers and explicit exclusions must be reported.");
        Require(plan.Manifest.Events.Single(entry => entry.Name == "RE::OtherEvent").Implementation == "generated-lazy-signal" &&
            plan.Manifest.Events.Single(entry => entry.Name == "RE::TerminalHacked::Event").Implementation == "generated-signal" &&
            plan.Events.Single(entry => entry.Declaration.Name == "RE::Seen").Status == "unsupported",
            "Events with a supported source must be emitted without an allowlist.");
        Require(plan.Methods.Length == methods.Count && plan.Events.Length == events.Count,
            "The planner must classify every declaration.");

        var reverse = BindingPlanner.Create(methods.Reverse().ToArray(), events.Reverse().ToArray(),
            types, policies, overrides, forms, freeScopes);
        Require(JsonSerializer.Serialize(plan.Manifest) == JsonSerializer.Serialize(reverse.Manifest),
            "Manifest generation depends on input ordering.");

        Reject(() => Plan(overrides with
        {
            Methods = new() { ["RE::Actor::SetReady"] = new(Signature: "bool (double)") }
        }));
        Reject(() => Plan(overrides with
        {
            Methods = new() { ["RE::Actor::SetReady"] = new(Signature: "bool (bool)", ParameterNames: []) }
        }));
        Reject(() => Plan(overrides with
        {
            Events = new() { ["RE::TerminalHacked::Event"] = new(Source: "RE::Missing::GetEventSource") }
        }));
        var withoutAliases = Plan(overrides with { Methods = new(), Events = new() });
        Require(withoutAliases.Manifest.Operations.Length == plan.Manifest.Operations.Length &&
            withoutAliases.Manifest.Events.Length == plan.Manifest.Events.Length,
            "Overrides must not function as an allowlist.");
        Console.WriteLine("Automatic binding discovery AST tests passed.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    private static void Reject(Action action)
    {
        try { action(); }
        catch (InvalidOperationException) { return; }
        throw new InvalidOperationException("Invalid planner input was accepted.");
    }
}
