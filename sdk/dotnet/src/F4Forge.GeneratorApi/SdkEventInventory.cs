using System.Reflection;
using F4Forge.Net.Actors.Events;
using F4Forge.Net.Events;
using F4Forge.Net.Player.Events;
using F4Forge.Net.UI.Events;

namespace F4Forge.GeneratorApi;

internal sealed record SdkApiEvent(string Name, string Type, string? NativeType);

internal static class SdkEventInventory
{
    // These associations come from the native adapters, not from similar names.
    private static readonly IReadOnlyDictionary<Type, string> NativeTypes = new Dictionary<Type, string>
    {
        [typeof(ActorDiedEvent)] = "RE::TESDeathEvent",
        [typeof(PlayerCellChangedEvent)] = "RE::BGSActorCellEvent",
        [typeof(PlayerLocationChangedEvent)] = "RE::TESActorLocationChangeEvent",
        [typeof(MenuChangedEvent)] = "RE::MenuOpenCloseEvent"
    };

    internal static IReadOnlyList<SdkApiEvent> Read()
    {
        var readEventName = typeof(SdkEventInventory).GetMethod(nameof(ReadEventName),
            BindingFlags.NonPublic | BindingFlags.Static)!;
        return typeof(IGameEvent).Assembly.GetExportedTypes()
            .Where(type => !type.IsAbstract && !type.ContainsGenericParameters && typeof(IGameEvent).IsAssignableFrom(type))
            .Select(type => new SdkApiEvent((string)readEventName.MakeGenericMethod(type).Invoke(null, null)!,
                type.FullName!, NativeTypes.GetValueOrDefault(type)))
            .OrderBy(entry => entry.Name, StringComparer.Ordinal)
            .ThenBy(entry => entry.Type, StringComparer.Ordinal)
            .ToArray();
    }

    private static string ReadEventName<TEvent>() where TEvent : IGameEvent => TEvent.EventName;
}
