# Native binding subsystem

The optional header-only subsystem in `native/src/modules/bindings/` adapts
statically selected C++ functions to the existing message channel. It is a
library used by feature modules, not another host, router, transport, or
component registry. Existing handwritten modules need no migration.

## Register a binding

Use a local `RegistrationScope` during a normal `ComponentRegistration`
start callback, then retain it until stop. Failed startup destroys the local
scope and removes any previously registered routes. Destroy the retained
scope before its channel and before any state referenced by handlers.

```cpp
auto scope = std::make_unique<bindings::RegistrationScope>(channel);
bindings::Method<static_cast<std::int16_t (RE::Actor::*)()>(&RE::Actor::GetLevel)>(
    *scope, "actors.get_level", [&channel](const DataValue& arguments) {
        return bindings::ResolveForm<RE::Actor>(channel, arguments);
    }, {});
```

The generator wraps this registration in a self-registering component.
The SDK exposes it as
`context.Messages.Query(new GetActorLevel(actor))` in
`F4Forge.Net.Actors.Queries`, on the game thread.

Free and static functions use `Function<&Target, WireArg1, WireArg2>`.
Pass an explicit precondition guard and an array of argument names. For
member functions, `Method<&Target, WireArg1, WireArg2>` takes a receiver
resolver instead. It must validate the operation's preconditions and return
a non-null dereferenceable lease that remains alive through result encoding.
The argument types and names describe the wire contract explicitly; use a
typed overload cast when required. A resolver must not queue or block on a
different channel thread.

The default codecs cover booleans, fixed-width integral values, finite
floating-point values and copied strings. Opt-in headers add bounded copied vectors,
optional values, explicit enum domains, BSFixedString and NiPoint3. Add explicit codecs for additional
value types after reviewing validation and lifetime semantics. There is no
implicit fallback, pointer encoding or dynamic dispatch by native address.
References and pointers returned by engine calls require handwritten copying
or identity adapters. A void function returns null. Engine-specific
validation (such as enum domains, string constraints and side-effect rules)
belongs to the feature, not the generic codec.

## Form identity and lifetime

The existing forms module owns the only session counter. The opt-in
`ResolveForm<T>` adapter checks `formId` and `session` through the existing
`forms.describe` route before performing a typed native lookup. It retains
a strong reference to a world reference while calling the method. No native
pointer crosses the channel. The nested call uses the configured serializer
and the existing recursive dispatch lane.

This deliberately avoids editing the private forms implementation or
introducing another world generation. It incurs an extra internal
serialization and lookup. If profiling warrants it, a future separately
approved change can expose the existing validation/resolution service
directly; it must not create a second session. As with the existing forms
service, this is validation at access time, not an atomic lock on the game
world. It does not make arbitrary engine functions safe.

## Scope and verification

The subsystem is opt-in. It does not automatically bind all CommonLibF4
methods, infer thread/ownership policies, replace existing event adapters,
or change the SDK ABI. Complex operations and events continue using their
current module patterns.

Build the normal host and run the standalone engine-independent tests:

```powershell
xmake f -m releasedbg -y
xmake -j 2
xmake -P native/src/tests/bindings -j 2
xmake run -P native/src/tests/bindings F4Forge.Bindings.Tests
```

The standalone suite checks the actual channel with two serializers,
typed invocation, validation, nested form checks, duplicate routes and
registration cleanup. It does not load CommonLibF4 or Fallout 4.
Verify the actor-level query in-game after data readiness, on the main
thread, then confirm rejection of an old form after loading a save.

## Reviewed generation

The independent [F4Forge.BindingGenerator](../sdk/dotnet/src/F4Forge.BindingGenerator)
project reuses the existing Clang inventory source files without modifying
the Markdown generator. The reviewed [manifest](../api/bindings.json) is
the only input selecting which native declarations to expose. Exact header,
scope, name and signature must match the live AST inventory. The generator
checks duplicate routes, supported types and the explicit game-world-form
policy. It emits C++ handlers into eight deterministic translation units under
`build/generated/native/`. The managed SDK uses a separate incremental
Roslyn source generator over the same manifest. Neither generated C++
nor generated C# sources are committed. The handwritten native module
source discovery is unchanged.

```powershell
dotnet run --project sdk/dotnet/src/F4Forge.BindingGenerator -c Release -- .
dotnet run --project sdk/dotnet/src/F4Forge.BindingGenerator -c Release -- . --check
dotnet run --project sdk/dotnet/src/F4Forge.BindingGenerator -c Release -- . --self-test
```

A normal `xmake` build runs the `F4Forge.NativeBindings` fenced dependency
before compiling the host. It invokes the CLI with `--emit`, which uses the
reviewed manifest without loading Clang or requiring a separate generation
command. The fixed shard filenames are registered even on a clean checkout;
each binding has a unique namespace. Stable hashing distributes bindings
over the shards and unchanged contents are not rewritten. Removing a
manifest entry replaces the affected shard rather than leaving old sources.

The full generator command validates the manifest against the live AST
and writes the ignored coverage report at `build/api/binding-coverage.json`.
It requires the same Windows C++ dependencies as the existing API inventory.
The `--check` command performs the same AST validation and compares the
expected shards with existing build outputs. The C++ compiler independently
checks the exact target types in a normal build. All generated files are
ignored by Git; the generator refuses to overwrite handwritten sources
or allow legacy generated files in the source tree.

The coverage report labels reviewed generated declarations and unclassified
ones; it is not a complete inventory of handwritten implementations or
in-game verification.

The initial manifest demonstrates scalar form methods with zero or more
primitive parameters, const and virtual member functions, a query and a
command. Static/free function bindings are supported manually by
`Function`; generation for their engine-specific policies is not enabled.
Pointer/reference results, complex parameters, resource-owning methods
and domain-sensitive operations need explicit adapters. No native method
is automatically considered safe merely because it appears in the AST.

## Event adapters

`BasicEventAdapter` owns a sink and explicit payload mapper; the
CommonLibF4 alias is `EventAdapter<T>`. Feature modules use the existing
`AdapterRegistration` and serialize their lifecycle calls. Attach and
detach are idempotent. Publication and exception isolation reuse
`Runtime::Invoke` and `Runtime::Publish`; the mapper can filter events
by returning `std::nullopt`. The module must keep its adapter alive
until the source has been detached and the runtime drained.

The manifest supports generation of explicitly reviewed static-source,
data-ready, signal-only events. The first example is
`RE::TerminalHacked::Event`, exposed as
`F4Forge.Net.Terminal.Events.TerminalHackedEvent`. It emits an empty
object; it does not expose a terminal ID. Rich event payloads and
session-dependent or non-static source lifetimes require explicit
handwritten policies. Availability and game behavior are not established
by the AST; validate the source and notification in Fallout 4.

```csharp
context.Subscribe<TerminalHackedEvent>(_ =>
{
    // Observe the notification.
});
```

A separate Native bindings CI workflow builds and runs the standalone
tests, runs generator and Roslyn driver self-tests, compiles the managed
SDK, and verifies generated native source against the live AST. The
regular host CI builds the generated game adapters and runs SDK tests.

## Managed compilation

[F4Forge.Net.SourceGenerator](../sdk/dotnet/src/F4Forge.Net.SourceGenerator)
is a .NET Standard 2.0 Roslyn incremental generator. A scoped
`Directory.Build.targets` imports it as an analyzer project reference
(`ReferenceOutputAssembly=false`) and supplies `api/bindings.json` as an
`AdditionalFiles` input. No change to the existing SDK project file is
required. The generator emits queries, commands and event contracts into
the compilation, preserving the existing public namespaces and routes.
It does not load Clang, read game headers or run inside Fallout 4.

```powershell
dotnet build sdk/dotnet/src/F4Forge.Net -c Release
dotnet run --project tests/dotnet/F4Forge.Net.SourceGenerator.Tests -c Release
```

The generator reports F4FB001 for invalid or missing manifests and emits
no partial API for invalid input. The normal output is the SDK assembly,
not a directory of managed source files. For debugging, Roslyn can emit
generated files to its intermediate output directory:

```powershell
dotnet build sdk/dotnet/src/F4Forge.Net -c Release -p:EmitCompilerGeneratedFiles=true
```

The generated contracts remain part of F4Forge.Net.dll and reuse its
existing operation and event contracts. The generator is a build-time
dependency only. The native CLI retains the live AST validation and
coverage reporting; it no longer emits any C# source files. The native
build rule in root xmake.lua generates C++ only in the ignored build
directory before compiling the host.
