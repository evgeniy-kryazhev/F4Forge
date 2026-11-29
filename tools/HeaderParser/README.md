# CommonLibF4 bindings

Building F4Forge from source requires the Windows x64 LLVM SDK, including `include/clang-c/Index.h`, `lib/libclang.lib`, `bin/libclang.dll` and Clang's resource headers. LLVM 21.1.8 was used with the pinned CommonLibF4 submodule. Set `LLVM_ROOT` to the SDK directory or configure XMake with `xmake f --llvm_dir="C:\Program Files\LLVM"`. LLVM is a build-time dependency. XMake links libffi into the native host.

`xmake build F4Forge.Bindings` regenerates the catalog. Building the host or the managed SDK also runs this target. Outputs are in `build/generated/bindings`:

- `AutoRegistry.cpp` registers typed C++ thunks in the host's method registry.
- `AutoEventSinks.h` projects CommonLibF4 event fields for the native sinks.
- `Bindings.g.cs` exposes typed wrappers in `F4Forge.Bridge.Bindings` and event payloads in `F4Forge.Bridge.Events`. Import `F4Forge.Bridge` for the examples below.
- `API.md` lists call names, return types, event names, payload fields and omitted members.

The parser traverses the public callable declarations in the `RE/Fallout.h` umbrella, including nested classes, namespaces, free functions, operators, and constructors. It reads the COFF symbol index from the linked `commonlibf4.lib` to resolve implementations supplied by the library. Concrete class specializations use their actual C++ types. For explicit instantiations, the parser asks Clang to resolve the public overload sets with the template arguments substituted.

Arguments and results support Boolean values, signed and unsigned integers through 64 bits, enums, and single- and double-precision floating point. The ABI targets MSVC on Windows x64. Pointers, C++ references and addresses of live native records use `nint`. A record passed by value is copied in C++. A mutable reference requires writable storage of the exact native type. An rvalue reference can leave the source in its moved-from state. Character pointers require the encoding and lifetime expected by the individual operation. C variadic wrappers take tagged trailing arguments and apply the C default argument promotions.

Constructors and methods returning records by value produce an owned `NativeValue`. Use `using` or call `Dispose()` on the thread required by the native type. Its destructor runs synchronously. The value's `Address` stays valid until disposal. A pointer or reference result borrows its target's lifetime.

```csharp
using var point = Bridge.InvokeValue("RE::NiPoint3::NiPoint3(float, float, float)", 3f, 4f, 0f);
float length = Bindings.NiPoint3.Length(point.Address);
```

The final section of `API.md` identifies exclusions such as open templates, deleted members, unavailable implementations and records that cannot be constructed or destroyed from the linked C++ code. Destruction of an owned object goes through `NativeValue.Dispose()`.

For example, a plugin holding a live `RE::NiPoint3*` as `nint point` can call either `Bridge.Invoke<float>("NiPoint3.SqrLength", point)` or `Bindings.NiPoint3.SqrLength(point)`. The full signature `RE::NiPoint3::SqrLength() const` stays valid when overloads are added. Overloaded short names carry a signature suffix.

Instance calls require the address of the **declaring C++ subobject**. Multiple inheritance can give a base subobject a different address from the complete object. The bridge checks argument tags, counts and required non-null references. The caller is responsible for native object type, lifetime and game-thread requirements.

## Subscribing to game events

The parser discovers public static methods and namespace functions named `GetEventSource()` returning a pointer to `RE::BSTEventSource<T>` or `RE::BSTGlobalEvent::EventSource<T>`. F4Forge attaches a typed sink when F4SE signals that game data is ready. Plugins can subscribe in `IPlugin.Start` and keep the returned `IDisposable` for the desired lifetime.

```csharp
var subscription = Bridge.On<Events.TESDeathEvent>(Events.TESDeathEvent.Name, (sender, args) =>
{
    if (args.Dead)
    {
        Console.WriteLine($"Actor 0x{args.ActorDying:X} died.");
    }
});
```

Handlers execute synchronously on the engine thread that raised the event. The SDK copies scalar and fixed-string values before invoking a handler. It projects pointer handles as numeric handles and the supported `BSTValueEvent<T>` payloads as nullable values. The sender is the source address. Pointer fields, `NiPointer<T>` targets, and embedded record addresses are borrowed. Use embedded record addresses during the callback. Sources with no projected fields still publish typed notifications. Custom plugin events continue to use `Bridge.Publish<T>` and `Bridge.On<T>`.

The parser also discovers public virtual `void On…Event(const T*)` callbacks on `RE::BSInputEventUser`. For payloads with a full definition and a public `TYPE` tag, it generates a single observer registered with `MenuControls` at F4SE input initialization. Registration is retried when game data becomes ready. Each callback copies public scalar fields including inherited fields and enum values. The `Next` property borrows the next input event address for the duration of the callback. The observer leaves the event's handled state untouched and publishes with a null sender. The generated catalog lists skipped callbacks and the reason for each omission.

For event sources inherited or stored by a particular game object, call the generated observer with the live owner's address, for example `Events.MenuOpenCloseEvent.ObserveUI(ui)`. It registers one shared sink on that instance. Repeated calls reuse it. `Bridge.On` delivers notifications synchronously and the sender identifies the event-source subobject. Disposing the managed subscription releases the handler. The native sink lives with the host and holds no pointer back to the owner.
