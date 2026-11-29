namespace F4Forge.Tests;

using System.Reflection;
using System.Reflection.Emit;
using F4Forge.Bridge;
using F4Forge.Forms;
using F4Forge.Strings;
using F4Forge.Weather;

public sealed class CommonLibCoverageTests
{
    private const BindingFlags PublicMethods =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [Theory]
    [InlineData(-1)]
    [InlineData(159)]
    [InlineData(163)] // ActiveEffect has an enum value beyond the end of the record name table.
    public void FormTypeNamesRejectIdsOutsideTheNativeTable(int formType)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => FormTypeNames.GetName(formType));
        Assert.Throws<ArgumentOutOfRangeException>(() => FormTypeNames.ToNativeString(formType));
    }

    [Fact]
    public void TypedWeatherLookupPreservesTheFormAddressAndRejectsOtherRecords()
    {
        var weather = Assert.IsType<TESWeather>(GameForm.Match<TESWeather>(0x1234, 0x39));
        Assert.Equal((nint)0x1234, weather.Handle);
        Assert.Null(GameForm.Match<TESWeather>(0x1234, 0x50));
    }

    [Fact]
    public void PluginFacingMethodsReachEveryCommonLibBindingAndObserver()
    {
        var assembly = typeof(Bindings).Assembly;
        var features = assembly.GetExportedTypes().Where(type => type.Namespace != typeof(Bindings).Namespace);
        // RE types live directly under Bindings. Other pinned CommonLib namespaces retain their own scope.
        var commonLibTypes = typeof(Bindings).GetNestedTypes()
            .Concat(NestedTypes(typeof(Bindings.F4SE)))
            .Concat(NestedTypes(typeof(Bindings.Scaleform)))
            .Concat(NestedTypes(typeof(Bindings.Std)));
        var bindings = commonLibTypes.SelectMany(type => type.GetMethods(PublicMethods));
        var observers = EventPayloads().SelectMany(type => type.GetMethods(PublicMethods))
            .Where(method => method.Name.StartsWith("Observe", StringComparison.Ordinal));
        var generated = bindings.Concat(observers).ToHashSet();
        var pending = new Queue<MethodBase>(features.SelectMany(type => type.GetMethods(PublicMethods)));
        var visited = new HashSet<MethodBase>();

        while (pending.TryDequeue(out var method))
        {
            if (!visited.Add(method))
            {
                continue;
            }
            if (method.DeclaringType?.TypeInitializer is { } initializer)
            {
                pending.Enqueue(initializer);
            }
            foreach (var target in CalledMethods(method))
            {
                if (target is MethodInfo call && generated.Remove(call))
                {
                    continue;
                }
                if (target.Module.Assembly == assembly && target.DeclaringType?.Namespace != typeof(Bindings).Namespace)
                {
                    pending.Enqueue(target);
                }
            }
        }

        Assert.Empty(generated.Select(method => $"{method.DeclaringType!.Name}.{method.Name}").Order());
    }

    [Fact]
    public void EveryGeneratedPayloadHasAPublicSdkEvent()
    {
        var exposed = typeof(Events).Assembly.GetExportedTypes()
            .Where(type => type.Namespace != typeof(Events).Namespace)
            .SelectMany(type => type.GetEvents(PublicMethods))
            .Select(info => info.EventHandlerType!)
            .Where(type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(EventHandler<>))
            .Select(type => type.GetGenericArguments()[0])
            .ToHashSet();
        Assert.Empty(EventPayloads().Except(exposed).Select(type => type.FullName).Order());
    }

    private static IEnumerable<Type> EventPayloads() =>
        typeof(Events).GetNestedTypes().Concat(typeof(SourceEvents).GetNestedTypes());

    [Fact]
    public void SourceSubscriptionsReceiveOnlyWhileAttachedToTheSdkEvent()
    {
        var sdkEvents = typeof(Bindings).Assembly.GetExportedTypes()
            .Where(type => type.Namespace != typeof(Bindings).Namespace)
            .SelectMany(type => type.GetEvents(PublicMethods))
            .Where(info => info.EventHandlerType!.IsGenericType)
            .ToLookup(info => info.EventHandlerType!);
        var verify = typeof(CommonLibCoverageTests).GetMethod(nameof(VerifySubscription),
            BindingFlags.NonPublic | BindingFlags.Static)!;
        foreach (var payload in typeof(SourceEvents).GetNestedTypes())
        {
            var sdkEvent = Assert.Single(sdkEvents[typeof(EventHandler<>).MakeGenericType(payload)]);
            var route = (string)payload.GetField("Name")!.GetRawConstantValue()!;
            verify.MakeGenericMethod(payload).Invoke(null, [sdkEvent, route]);
        }
    }

    private static void VerifySubscription<T>(EventInfo sdkEvent, string route) where T : struct
    {
        var deliveries = 0;
        var source = (nint)0x1234;
        void OnEvent(object? sender, T payload)
        {
            Assert.Equal(source, Assert.IsType<nint>(sender));
            Assert.Equal(default(T), payload);
            deliveries++;
        }

        EventHandler<T> handler = OnEvent;
        sdkEvent.AddEventHandler(null, handler);
        try
        {
            Bridge.Publish(route, source, default(T));
            Assert.Equal(1, deliveries);
        }
        finally
        {
            sdkEvent.RemoveEventHandler(null, handler);
        }
        Bridge.Publish(route, source, default(T));
        Assert.Equal(1, deliveries);
    }

    private static IEnumerable<Type> NestedTypes(Type parent)
    {
        foreach (var child in parent.GetNestedTypes())
        {
            yield return child;
            foreach (var descendant in NestedTypes(child))
            {
                yield return descendant;
            }
        }
    }

    // Decode instructions so bytes in a literal or branch offset cannot be mistaken for a method call.
    private static readonly Dictionary<short, OpCode> OpCodesByValue = typeof(OpCodes).GetFields()
        .Where(field => field.FieldType == typeof(OpCode))
        .Select(field => (OpCode)field.GetValue(null)!)
        .ToDictionary(code => code.Value);

    private static IEnumerable<MethodBase> CalledMethods(MethodBase method)
    {
        if (method.GetMethodBody()?.GetILAsByteArray() is not { } bytes)
        {
            yield break;
        }
        for (var index = 0; index < bytes.Length;)
        {
            short value = bytes[index++];
            if (value == 0xFE)
            {
                value = unchecked((short)(0xFE00 | bytes[index++]));
            }
            var operand = OpCodesByValue[value].OperandType;
            if (operand == OperandType.InlineMethod)
            {
                var token = BitConverter.ToInt32(bytes, index);
                var target = method.Module.ResolveMethod(token, method.DeclaringType?.GetGenericArguments(),
                    method.IsGenericMethod ? method.GetGenericArguments() : null);
                if (target is not null)
                {
                    yield return target;
                }
            }
            index += operand switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineI or OperandType.ShortInlineVar or OperandType.ShortInlineBrTarget => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + 4 * BitConverter.ToInt32(bytes, index),
                _ => 4
            };
        }
    }
}
