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

Generated adapters use the context-aware EngineMethod/EngineFunction helpers
and wrap their registrations in self-registering components.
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

The subsystem is opt-in for callers. It automatically plans every supported
CommonLibF4 declaration, but does not infer arbitrary engine ownership,
replace existing event adapters, or change the SDK ABI. Complex operations and events continue using their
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

## Automatic discovery

The independent [F4Forge.BindingGenerator](../sdk/dotnet/src/F4Forge.BindingGenerator)
reuses the Clang method/event inventory and discovers free-function
namespaces directly from the AST. The planner derives native and managed
contracts without a per-method allowlist:

- Read all public method/function declarations and native event candidates.
- Read the concrete form types supported by CommonLibF4's
  `TESFormUtil.h` resolver table; add a few known base-form classes.
- Discover singleton receivers through an exact static `GetSingleton`
  declaration returning the owning class pointer or reference.
- Discover static methods and namespace functions independently of receiver
  types.
- Map supported wire types, retain exact overload signatures and assign
  stable signature-derived identifiers. Unsupported declarations are
  classified with the missing result/argument type or receiver strategy.
- Discover unique supported static event sources. New signals are lazy:
  they do not attach native sinks during host startup.

| File | Ownership |
| --- | --- |
| [types.json](../api/types.json) | Enabled shared native-to-managed type mappings |
| [policies.json](../api/policies.json) | Automatic discovery switches and extra base form receiver types |
| [overrides.json](../api/overrides.json) | Optional high-level aliases, overload/name/route overrides, explicit exclusions and source selection |
| [bindings.json](../api/bindings.json) | Generated committed data snapshot; do not edit manually |

New compatible declarations do not require an entry in overrides.json.
The planner emits the low-level contracts in `F4Forge.Net.Native.Commands`
and signals in `F4Forge.Net.Native.Events`. Low-level operations default
to commands, including const functions, because a C++ qualifier cannot
establish absence of side effects. Existing high-level aliases retain
their query/command semantics and routes. Signature-derived suffixes
separate overloads and keep their names stable when another overload is
introduced. Native routes use the `native.` prefix.

The shared type mapper supports scalar integers and booleans, finite
floating-point values, void results, copied strings/string views,
`BSFixedString`, `NiPoint3`, and typed form pointer/reference arguments
and results. Form arguments carry only form ID and session; their type,
scope and current existence are validated before invocation. A returned
form is represented by a copied `FormSnapshot?`, never a pointer. Native
pointer parameters are non-null by default because nullability cannot be
inferred from C++ spelling. Mutable references to non-form values,
arbitrary engine pointers, callbacks, generic enum domains, additional
structures and unmanaged object lifetimes still require adapters.

The auto-generated API is experimental. AST compatibility and successful
compilation do not prove that an engine function is safe in every game
state. Low-level calls require game-thread/world readiness, and explicit
denylist entries avoid known incompatible ownership or thread policies.
Do not assume that calling a low-level command is equivalent to a
reviewed high-level operation.

```powershell
dotnet run --project sdk/dotnet/src/F4Forge.BindingGenerator -c Release -- . --refresh-manifest
dotnet run --project sdk/dotnet/src/F4Forge.BindingGenerator -c Release -- . --check
dotnet run --project sdk/dotnet/src/F4Forge.BindingGenerator -c Release -- . --self-test
```

Refresh validates the live declarations, regenerates the snapshot and
native shards, and writes the full inventory to `build/api/api.json`
and detailed classification to `build/api/binding-coverage.json`.
The snapshot is versioned data to allow standalone SDK builds without
Clang. Neither generated C++ nor generated C# source is committed.
Normal xmake builds invoke `--emit` to populate the eight ignored
translation units. The AST check independently replans from the live
inventory, compares the snapshot and checks the generated native source.
Report coverage is not game-verified implementation coverage.

## Event adapters

`BasicEventAdapter` owns a sink and explicit payload mapper; the
CommonLibF4 alias is `EventAdapter<T>`. Feature modules use the existing
`AdapterRegistration` and serialize their lifecycle calls. Attach and
detach are idempotent. Publication and exception isolation reuse
`Runtime::Invoke` and `Runtime::Publish`; the mapper can filter events
by returning `std::nullopt`. The module must keep its adapter alive
until the source has been detached and the runtime drained.

The planner automatically generates a signal for every candidate with
one supported static source. The existing `TerminalHackedEvent` alias
retains automatic attachment. Other generated signals require explicit
activation on the game thread via `NativeSignals.Enable<TEvent>(context)`
and normal `context.Subscribe<TEvent>()`. An unavailable source returns
false. The native adapter detaches when data readiness is lost or the
host stops; activation can be repeated. A signal exposes no native
payload, so it is not a complete typed event mapping. Rich payloads,
non-static sources and source-specific lifetime policies remain work
for the event adapter layer.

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
coverage reporting and now regenerates the shared data snapshot; it no longer emits any C# source files. The native
build rule in root xmake.lua generates C++ only in the ignored build
directory before compiling the host.
