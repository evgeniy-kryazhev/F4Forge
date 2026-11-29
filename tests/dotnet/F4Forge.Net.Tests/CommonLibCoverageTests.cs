namespace F4Forge.Tests;

using System.Reflection;
using System.Reflection.Emit;
using F4Forge.Bridge;
using F4Forge.Forms;
using F4Forge.Weather;

public sealed class CommonLibCoverageTests
{
    private const BindingFlags PublicMethods =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

    [Fact]
    public void TypedWeatherLookupPreservesTheFormAddressAndRejectsOtherRecords()
    {
        var weather = Assert.IsType<TESWeather>(GameForm.Match<TESWeather>(0x1234, 0x39));
        Assert.Equal((nint)0x1234, weather.Handle);
        Assert.Null(GameForm.Match<TESWeather>(0x1234, 0x50));
    }

    [Fact]
    public void PluginFacingMethodsReachEveryGeneratedReBindingAndObserver()
    {
        var assembly = typeof(Bindings).Assembly;
        var features = assembly.GetExportedTypes().Where(type => type.Namespace != typeof(Bindings).Namespace);
        var generated = typeof(Bindings).GetNestedTypes().Concat(typeof(Events).GetNestedTypes())
            .SelectMany(type => type.GetMethods(PublicMethods))
            .Where(method => method.DeclaringType!.DeclaringType == typeof(Bindings)
                || method.Name.StartsWith("Observe", StringComparison.Ordinal))
            .ToHashSet();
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
        Assert.Empty(typeof(Events).GetNestedTypes().Except(exposed).Select(type => type.Name).Order());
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
