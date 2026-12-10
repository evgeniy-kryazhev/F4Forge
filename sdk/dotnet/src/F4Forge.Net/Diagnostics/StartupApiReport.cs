using System.Reflection;
using System.Text;
using F4Forge.Net.Diagnostics.Queries;
using F4Forge.Net.Events;
using F4Forge.Net.Messaging;
using F4Forge.Net.Operations;

namespace F4Forge.Net.Diagnostics;

internal static class StartupApiReport
{
    internal static void Log(IMessageChannel messages, Action<string> log)
    {
        try
        {
            var readEventName = typeof(StartupApiReport).GetMethod(nameof(ReadEventName), BindingFlags.NonPublic | BindingFlags.Static)!;
            var events = typeof(StartupApiReport).Assembly.GetExportedTypes()
                .Where(type => !type.IsAbstract && !type.ContainsGenericParameters && typeof(IGameEvent).IsAssignableFrom(type))
                .Select(type => $"{readEventName.MakeGenericMethod(type).Invoke(null, null)} ({type.FullName})")
                .Order(StringComparer.Ordinal)
                .ToArray();

            var report = new StringBuilder();
            AppendMethods(messages, report);
            report.AppendLine($"C# SDK public events ({events.Length}):");
            foreach (var eventName in events)
            {
                report.Append("  ").AppendLine(eventName);
            }

            log(report.ToString().TrimEnd());
        }
        catch (Exception exception)
        {
            log($"Could not log the SDK startup catalog: {exception.Message}");
        }
    }

    private static void AppendMethods(IMessageChannel messages, StringBuilder report)
    {
        try
        {
            var methods = messages.Query(new GetRegisteredMethods());
            report.AppendLine($"Channel methods ({methods.Length}):");
            foreach (var method in methods)
            {
                report.Append("  ").AppendLine(method);
            }
        }
        catch (Exception exception)
        {
            report.AppendLine($"Channel methods unavailable: {exception.Message}");
        }
    }

    private static string ReadEventName<TEvent>() where TEvent : IGameEvent
    {
        return TEvent.EventName;
    }
}
