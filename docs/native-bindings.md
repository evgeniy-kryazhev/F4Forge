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

See [level.cpp](../native/src/modules/actors/level.cpp) for the complete
self-registering module. The SDK exposes it as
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
floating-point values and copied strings. Add explicit codecs for additional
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

The subsystem is opt-in and deliberately small. It does not automatically
bind all CommonLibF4 methods, infer thread/ownership policies, generate
bindings from AST, alter event adapters, or change the SDK ABI. Complex
operations and events continue using their current module patterns.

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
