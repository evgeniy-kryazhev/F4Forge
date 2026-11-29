using System.Globalization;

namespace F4Forge.Tests.BridgeProbe;

using F4Forge.Bridge;
using F4Forge.Geometry;
using F4Forge.Input;
using F4Forge.Pipboy;
using F4Forge.Plugins;

public sealed class BridgeProbePlugin : IPlugin
{
    public void Start(PluginContext context)
    {
        var point = Bridge.Invoke<nint>("Test_GetPoint");
        CheckExpandedBindings(point);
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
        if (System.Runtime.InteropServices.Marshal.PtrToStructure<float>(rectangle.Address) != 1f)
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
