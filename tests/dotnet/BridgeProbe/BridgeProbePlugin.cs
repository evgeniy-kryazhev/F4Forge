using System.Globalization;

namespace F4Forge.Tests.BridgeProbe;

using F4Forge.Bridge;
using F4Forge.Geometry;
using F4Forge.Input;
using F4Forge.Inventory;
using F4Forge.Pipboy;
using F4Forge.Plugins;
using F4Forge.Runtime;
using F4Forge.Scaleform.Values;
using InputMap = F4Forge.F4SE.Input.InputMap;

public sealed class BridgeProbePlugin : IPlugin
{
    public void Start(PluginContext context)
    {
        var point = Bridge.Invoke<nint>("Test_GetPoint");
        CheckExpandedBindings(point);
        CheckNativeData();
        CheckVTableAddresses();
        var squaredLength = Bridge.Invoke<float>("NiPoint3.SqrLength", point);
        var dotProduct = Bindings.NiPoint3.Dot(point, point);
        if (squaredLength != 25f || dotProduct != 25f)
        {
            throw new InvalidOperationException($"Generated CommonLibF4 bindings returned {squaredLength} and {dotProduct}.");
        }
        // This CommonLib static method compares pointers without accessing the game runtime.
        if (!Bindings.BGSInventoryList.StandardObjectCompareCallbackFn(0, 0))
        {
            throw new InvalidOperationException("Generated static binding should consider two null pointers equal.");
        }

        var sum = Bridge.Invoke<int>("Test_Add", 2, 3);
        if (sum != 5)
        {
            throw new InvalidOperationException($"Test_Add(2, 3) returned {sum}, expected 5.");
        }

        string? receivedMessage = null;
        using var subscription = Bridge.On<string>("Test_Message", (sender, args) =>
        {
            if (sender is not null)
            {
                throw new InvalidOperationException("Expected a native event without a sender.");
            }
            receivedMessage = args;
            context.Log.Info(args);
        });
        var delivered = Bridge.Invoke<int>("Test_EmitMessage");
        if (delivered != 1 || receivedMessage != "Привет из F4Forge")
        {
            throw new InvalidOperationException("The plugin did not receive the native UTF-8 event.");
        }

        CheckCommonLibEvent();
        CheckInputEvents();
        var resultPath = Path.Combine(context.Directory, "bridge-result.txt");
        File.WriteAllText(resultPath, sum.ToString(CultureInfo.InvariantCulture));
    }

    private static void CheckExpandedBindings(nint point)
    {
        NiPoint3 retainedView;
        using (var xAxis = NiPoint3.Create(1f, 0f, 0f))
        using (var yAxis = NiPoint3.Create(0f, 1f, 0f))
        using (var zAxis = xAxis.Value.Cross(yAxis.Value))
        {
            retainedView = zAxis.Value;
            if (retainedView.SqrLength() != 1f || retainedView.Dot(xAxis.Value) != 0f)
            {
                throw new InvalidOperationException("Typed SDK constructors or vector operations returned the wrong result.");
            }
        }
        try
        {
            _ = retainedView.Handle;
            throw new InvalidOperationException("A disposed SDK value still exposed its address.");
        }
        catch (ObjectDisposedException)
        {
            // The plugin retained a view beyond the lifetime of its owning result.
        }
        using var axis = Bridge.InvokeValue("RE::NiPoint3::NiPoint3(float, float, float)", 0f, 0f, 1f);
        using var cross = Bindings.NiPoint3.Cross(point, axis.Address);
        if (Bindings.NiPoint3.Length(cross.Address) != 5f)
        {
            throw new InvalidOperationException("Construction, record return or out-of-line method failed.");
        }
        var component = Bridge.Invoke<nint>("RE::NiPoint3::operator[](unsigned long long) const", cross.Address, 1UL);
        if (System.Runtime.InteropServices.Marshal.PtrToStructure<float>(component) != -3f)
        {
            throw new InvalidOperationException("Incorrect reference return or 64-bit index.");
        }

        var sample = Bridge.Invoke<nint>("Test_GetVariadicSample");
        if (!Bridge.Invoke<bool>("Test_CheckVarargs", sample, 3, (short)-321, 1.25f, 0xFEED0123456789ABUL))
        {
            throw new InvalidOperationException("Incorrect C variadic promotions.");
        }

        using var rectangle = Bridge.InvokeValue("RE::NiRect<float>::NiRect(float, float, float, float)", 1f, 2f, 3f, 4f);
        if (System.Runtime.InteropServices.Marshal.PtrToStructure<float>(rectangle.Address) != 1f ||
            NativeData.RE__NiRect_3Cfloat_3E.Read_left(rectangle.Address) != 1f)
        {
            throw new InvalidOperationException("Incorrect concrete template constructor.");
        }

        var lightStates = new List<bool?>();
        using var subscription = Bridge.On<Events.PipboyLightEvent>(Events.PipboyLightEvent.Name,
            (_, data) => lightStates.Add(data.Value));
        var sdkLightStates = new List<bool?>();
        void OnLight(object? sender, Events.PipboyLightEvent data) => sdkLightStates.Add(data.Value);
        PipboyEvents.OnPipboyLight += OnLight;
        try
        {
            Bridge.InvokeVoid("Test_EmitLightStates");
        }
        finally
        {
            PipboyEvents.OnPipboyLight -= OnLight;
        }
        if (sdkLightStates is not [null, false, true])
        {
            throw new InvalidOperationException("The Pip-Boy SDK event lost a native light state.");
        }
        if (lightStates is not [null, false, true])
        {
            throw new InvalidOperationException("An optional event field lost its presence or value.");
        }

        try
        {
            Events.MenuOpenCloseEvent.ObserveUI(0);
            throw new InvalidOperationException("The instance observer accepted a null UI.");
        }
        catch (ArgumentException)
        {
            // The source binding exists and checked its borrowed owner before touching the game.
        }
    }

    private static void CheckVTableAddresses()
    {
        using var process = System.Diagnostics.Process.GetCurrentProcess();
        var moduleBase = process.MainModule!.BaseAddress;
        if (VTables.GetAddress("Actor") != moduleBase + 0x1000 ||
            VTables.GetAddress("Actor", 1) != moduleBase + 0x2000 ||
            VTables.GetAddress("Actor", 16) != moduleBase + 0x3000 ||
            VTables.GetAddress("Setting") != moduleBase + 0x4000)
        {
            throw new InvalidOperationException("VTable lookup returned an address different from the test Address Library mapping.");
        }
        foreach (var (name, index) in new[] { ("Actor", -1), ("Actor", 17), ("Setting", 1), ("actor", 0), ("Actor\0Other", 0) })
        {
            try
            {
                VTables.GetAddress(name, index);
                throw new InvalidOperationException($"VTable lookup accepted '{name}' at index {index}.");
            }
            catch (ArgumentException)
            {
                // An invalid name or index cannot select an Address Library ID.
            }
        }
    }

    private static void CheckNativeData()
    {
        using var point = Bindings.NiPoint3.CreateOverload168a402f2dd8565d(1f, 2f, 3f);
        NativeData.RE__NiPoint3.Write_y(point.Address, 7f);
        var unit = NativeData.RE__NiPoint3.Address_UNIT_X();
        if (NativeData.RE__NiPoint3.Read_y(point.Address) != 7f || Bindings.NiPoint3.SqrLength(point.Address) != 59f ||
            NativeData.RE__NiPoint3.Read_x(unit) != 1f || NativeLayouts.RE__NiPoint3 != (12, 4))
        {
            throw new InvalidOperationException("Native field access, static storage or target layout is incorrect.");
        }
        var padUp = InputMap.XInputToScePadOffset(1);
        if ((int)NativeEnums.Scaleform__StatBasicValues.kStat_EntryCount != 512 ||
            padUp == 1 || InputMap.ScePadOffsetToXInput(padUp) != 1)
        {
            throw new InvalidOperationException("CommonLibF4 namespace or enum binding is incorrect.");
        }
        using var integer = GFxValue.Create(42);
        if (!integer.Value.IsInt() || integer.Value.GetInt() != 42)
        {
            throw new InvalidOperationException("The Scaleform SDK did not preserve the integer value.");
        }
        CheckBitFields();
        CheckExplicitSourceEvent();
    }

    private static void CheckExplicitSourceEvent()
    {
        var deliveries = 0;
        void OnEquipped(object? sender, SourceEvents.ActorItemEquippedEvent payload)
        {
            if (sender is not nint address || address == 0 || payload.Item != 0 || payload.Equipper != 0)
            {
                throw new InvalidOperationException("The equipment notification carried an unexpected source or payload.");
            }
            deliveries++;
        }
        InventoryEvents.OnActorItemEquipped += OnEquipped;
        try
        {
            Bridge.InvokeVoid("Test_EmitEquippedItem");
        }
        finally
        {
            InventoryEvents.OnActorItemEquipped -= OnEquipped;
        }
        Bridge.InvokeVoid("Test_EmitEquippedItem");
        if (deliveries != 1)
        {
            throw new InvalidOperationException($"Expected exactly one equipment notification, received {deliveries}.");
        }
        try
        {
            InventoryEvents.ObserveActorItemEquipped(0);
            throw new InvalidOperationException("The generated observer accepted a null source.");
        }
        catch (ArgumentException)
        {
            // A null reference must be rejected before entering the engine.
        }
    }

    private static unsafe void CheckBitFields()
    {
        // This record contains only unsigned integers and bit-fields.
        uint* storage = stackalloc uint[NativeLayouts.RE__AIDATA_5FGAME.Size / sizeof(uint)];
        storage[0] = 0;
        var address = (nint)storage;
        NativeData.RE__AIDATA_5FGAME.Write_confidence(address, 5);
        NativeData.RE__AIDATA_5FGAME.Write_aggression(address, 3);
        if (NativeData.RE__AIDATA_5FGAME.Read_confidence(address) != 5 ||
            NativeData.RE__AIDATA_5FGAME.Read_aggression(address) != 3)
        {
            throw new InvalidOperationException("A bit-field write changed an adjacent member.");
        }
    }

    private static void CheckCommonLibEvent()
    {
        var deliveries = 0;
        Events.TESObjectLoadedEvent received = default;
        using (Bridge.On<Events.TESObjectLoadedEvent>(Events.TESObjectLoadedEvent.Name, (sender, args) =>
        {
            if (sender is not nint address || address == 0)
            {
                throw new InvalidOperationException("Missing native event source.");
            }
            deliveries++;
            received = args;
        }))
        {
            if (!Bridge.Invoke<bool>("Test_EmitObjectLoaded"))
            {
                throw new InvalidOperationException("The generated sink stopped event propagation.");
            }
        }
        Bridge.Invoke<bool>("Test_EmitObjectLoaded");
        if (deliveries != 1 || received.FormID != 0xFEDC1234u || !received.Loaded)
        {
            throw new InvalidOperationException("Incorrect generated event payload or subscription lifetime.");
        }
    }

    private static void CheckInputEvents()
    {
        var buttons = new List<Events.ButtonEvent>();
        var characters = new List<uint>();
        var movements = new List<(int, int)>();
        var positions = new List<(int, int)>();
        void Button(object? sender, Events.ButtonEvent args) => buttons.Add(args);
        void Character(object? sender, Events.CharacterEvent args) => characters.Add(args.CharCode);
        void MouseMove(object? sender, Events.MouseMoveEvent args) => movements.Add((args.MouseInputX, args.MouseInputY));
        void CursorMove(object? sender, Events.CursorMoveEvent args) => positions.Add((args.CursorPosX, args.CursorPosY));

        InputEvents.OnButton += Button;
        InputEvents.OnCharacter += Character;
        InputEvents.OnMouseMove += MouseMove;
        InputEvents.OnCursorMove += CursorMove;
        try
        {
            if (!Bridge.Invoke<bool>("Test_EmitInput"))
            {
                throw new InvalidOperationException("The generated input handler accepted the wrong event types.");
            }
        }
        finally
        {
            InputEvents.OnButton -= Button;
            InputEvents.OnCharacter -= Character;
            InputEvents.OnMouseMove -= MouseMove;
            InputEvents.OnCursorMove -= CursorMove;
        }
        Bridge.Invoke<bool>("Test_EmitInput");
        if (buttons is not [{ Device: 0, IdCode: 30, Value: 1f, HeldDownSecs: 0f },
                            { Device: 1, IdCode: 1, Value: 0f, HeldDownSecs: 0.25f }]
            || characters is not [0x0416u] || movements is not [(-7, 3)] || positions is not [(320, 240)])
        {
            throw new InvalidOperationException("Incorrect input snapshots, delivery count, or subscription lifetime.");
        }
    }
}
