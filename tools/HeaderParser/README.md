# CommonLibF4 bindings

## Native plugin SDKs

Place the upstream SDK under `native/lib/<library>/` and run `xmake build F4Forge.Bindings`. HeaderParser scans its `include` directory, or the library root when it has no `include` directory. In the same run it writes native C++ operations to `build/generated/bindings/plugins/NativeAPI.h`, then parses those operations with the CommonLibF4 catalog pass. The results appear in the existing `AutoRegistry.cpp`, `Bindings.g.cs` and `API.md`.

Discovery supports named C exports and a `<prefix>_GetAPI` export returning a function table. A versioned getter takes a 32-bit unsigned argument and publishes `<prefix>_ABI_VERSION` in its headers. The host requests that header version before reading slots. An older DLL that declines the version is treated as unavailable. The host locates exports among already-loaded modules and rejects ambiguous matches. C++-only SDKs without a discoverable C entry point are reported in the catalog.

Call generated methods through `Bindings`. Native record factories return `NativeValue` and their generated setters run on the native side. To enable a callback field, subscribe with `Bridge.On<Bridge.NativeCallback>` using its generated `Events` constant and call its generated enable method. The payload lists argument bits in declaration order. Set `Reply` during dispatch for a scalar return. A callback's borrowed pointer arguments are valid only for that call.

Building F4Forge from source requires the Windows x64 LLVM SDK, including `include/clang-c/Index.h`, `lib/libclang.lib`, `bin/libclang.dll` and Clang's resource headers. LLVM 21.1.8 was used with the pinned CommonLibF4 submodule. Set `LLVM_ROOT` to the SDK directory or configure XMake with `xmake f --llvm_dir="C:\Program Files\LLVM"`. LLVM is a build-time dependency. XMake links libffi into the native host.

`xmake build F4Forge.Bindings` regenerates the catalog. Building the host or the managed SDK also runs this target. Outputs are in `build/generated/bindings`:

- `AutoRegistry.cpp` registers typed C++ thunks in the host's method registry.
- `CommonLibHeaders.h` includes the library umbrellas. Generation checks the actual Clang include graph against every header in the pinned CommonLibF4 include directory.
- `AutoData.cpp` resolves static storage, instance members and base subobjects with C++ expressions. The compiler performs bit-field reads and writes.
- `AutoEventSinks.h` projects CommonLibF4 event fields for the native sinks.
- `Bindings.g.cs` exposes typed wrappers in `F4Forge.Bridge.Bindings` and event payloads in `F4Forge.Bridge.Events`. Import `F4Forge.Bridge` for the examples below.
- `API.md` lists call names, return types, event names, payload fields and omitted members.

The parser follows declarations originating in the pinned public headers, including namespace extensions, nested classes, free functions, operators and constructors. RE methods retain their original wrapper names. Other native namespaces have their own group under `Bindings`, for example `Bindings.F4SE.InputMap`. The parser reads the COFF symbol index from the linked `commonlibf4.lib` to resolve implementations supplied by the library. For explicit instantiations, Clang resolves overload sets with the template arguments substituted.

`NativeEnums` preserves enum widths and values. `NativeLayouts` gives target sizes and alignments in bytes. `NativeData` provides borrowed field and variable addresses, scalar accessors, and base-subobject conversions. For example, `NativeData.RE__NiPoint3.Read_x(point)` reads the X coordinate and `NativeData.RE__NiPoint3.Address_UNIT_X()` returns the address of the constant unit vector. Only write through a mutable, live object. Use the engine's synchronization and respect the active union member. Static data and generated routes belong to the running host build.

`F4Forge.Runtime.VTables.GetAddress("Actor")` resolves the primary virtual table through the running game's Address Library. Pass a zero-based table index for additional tables, for example `VTables.GetAddress("Actor", 1)`. The name is the case-sensitive identifier in `RE::VTABLE`. All catalogued arrays share the generated bridge operation `NativeVTables.GetAddress`.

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

When CommonLibF4 declares a sink but provides no discoverable source, `SourceEvents` exposes the payload and an `ObserveSource(nint)` method. Pass the exact live `BSTEventSource<T>*` before waiting for delivery. A forward-declared payload can still notify subscribers with its source address. Its fields require a definition. The catalog lists the source requirement separately from snapshot fields.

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
