using System.Text.Json;

namespace F4Forge.GeneratorApi;

internal static class BindingPlannerTests
{
    internal static void Run(string root, IReadOnlyDictionary<string, string> types)
    {
        var fixture = Path.Combine(root, "sdk/dotnet/src/F4Forge.BindingGenerator/fixtures");
        var (methods, events) = BindingAstReader.Read(Path.Combine(fixture, "BindingFixture.h"),
            ["-x", "c++", "-std=c++23", "--target=x86_64-pc-windows-msvc"], fixture);

        var policies = new BindingPolicies(new()
        {
            ["RE::Actor"] = new("Actors", "actors", "Actor", "game-world-form", ["GetReady"], ["SetReady"])
        }, new()
        {
            ["RE::TerminalHacked::Event"] = new("Terminal", "TerminalHackedEvent", "game.terminal.hacked", "generated-signal")
        });
        var overrides = new BindingOverrides(new()
        {
            ["RE::Actor::SetReady"] = new(Signature: "bool (bool)", ParameterNames: ["Ready"])
        }, new(), new()
        {
            ["RE::Actor::Internal"] = "Internal engine operation."
        }, new()
        {
            ["RE::ExcludedEvent"] = "Not exposed."
        });

        var plan = BindingPlanner.Create(methods, events, types, policies, overrides);
        var query = plan.Manifest.Operations.Single(operation => operation.Kind == "query");
        Require(query.Header == "BindingFixture.h" && query.Scope == "RE::Actor" &&
            query.Signature == "bool () const" && query.IsConst && query.Result == "bool" &&
            query.Sdk == "GetActorReady" && query.Route == "actors.get_ready" && query.Parameters.Length == 0,
            "Query metadata was not inferred from AST and receiver policy.");
        var command = plan.Manifest.Operations.Single(operation => operation.Kind == "command");
        Require(command.Sdk == "SetActorReady" && command.Signature == "bool (bool)" &&
            command.Parameters.Single() == new BindingParameter("Ready", "bool"),
            "Overload or parameter override was not respected.");
        var signal = plan.Manifest.Events.Single();
        Require(signal.Source == "RE::TerminalHacked::GetEventSource" && signal.Header == "BindingFixture.h",
            "Event source was not inferred from AST.");

        Require(plan.Methods.Single(entry => entry.Declaration.Name == "HasFlag").Status == "unreviewed",
            "Compatible unapproved methods must not be emitted.");
        Require(plan.Methods.Single(entry => entry.Declaration.Name == "Global").Status == "unsupported",
            "Static methods must not use form receiver policies.");
        Require(plan.Methods.Single(entry => entry.Declaration.Name == "GetUnsafe").Status == "unsupported",
            "Pointer results must not be generated.");
        Require(plan.Methods.Single(entry => entry.Declaration.Name == "Internal").Status == "excluded",
            "Explicit exclusion was not preserved.");
        Require(plan.Methods.Single(entry => entry.Declaration.Name == "SetReady" &&
            entry.Declaration.Signature == "bool (float)").Status == "unreviewed",
            "An approved overload must not implicitly approve other overloads.");
        Require(plan.Events.Single(entry => entry.Declaration.Name == "RE::Seen").Status == "unsupported" &&
            plan.Events.Single(entry => entry.Declaration.Name == "RE::OtherEvent").Status == "unreviewed" &&
            plan.Events.Single(entry => entry.Declaration.Name == "RE::ExcludedEvent").Status == "excluded",
            "Event candidate classification was incorrect.");

        var reverse = BindingPlanner.Create(methods.Reverse().ToArray(), events.Reverse().ToArray(), types, policies, overrides);
        Require(JsonSerializer.Serialize(plan.Manifest) == JsonSerializer.Serialize(reverse.Manifest),
            "Manifest generation depends on input ordering.");

        Reject(() => BindingPlanner.Create(methods, events, types, policies, overrides with { Methods = new() }));
        Reject(() => BindingPlanner.Create(methods, events, types, policies, overrides with
        {
            Methods = new() { ["RE::Actor::SetReady"] = new(Signature: "bool (double)") }
        }));
        Reject(() => BindingPlanner.Create(methods, events, types, policies, overrides with
        {
            Methods = new() { ["RE::Actor::SetReady"] = new(Signature: "bool (bool)", ParameterNames: []) }
        }));
        Reject(() => BindingPlanner.Create(methods, events, types, policies, overrides with
        {
            EventSources = new() { ["RE::TerminalHacked::Event"] = "RE::Missing::GetEventSource" }
        }));
        Reject(() => BindingPlanner.Create(methods, events, types, policies, overrides with
        {
            ExcludedMethods = new() { ["RE::Actor::GetReady"] = "Conflicting approval." }
        }));
        Reject(() => BindingPlanner.Create(methods.Where(method => method.Name != "GetReady").ToArray(),
            events, types, policies, overrides));
        var noBool = types.Where(entry => entry.Key != "bool").ToDictionary(entry => entry.Key, entry => entry.Value);
        Reject(() => BindingPlanner.Create(methods, events, noBool, policies, overrides));
        Console.WriteLine("Binding planner AST and policy tests passed.");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    private static void Reject(Action action)
    {
        try { action(); }
        catch (InvalidOperationException) { return; }
        throw new InvalidOperationException("Invalid planner input was accepted.");
    }
}
