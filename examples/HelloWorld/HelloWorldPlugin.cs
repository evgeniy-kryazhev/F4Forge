using F4Forge.Configuration;
using F4Forge.Game;
using F4Forge.Input;
using F4Forge.Plugins;

namespace Examples.HelloWorld;

public sealed class HelloWorldPlugin : IPlugin
{
    public void Start(PluginContext context)
    {
        var settings = context.Configuration.AddConfiguration<HelloWorldSettings>();
        context.Configuration.Changed += (_, change) =>
            context.Log.Info($"{change.PropertyName} = {change.NewValue}");
        GameEvents.OnGameLoaded += (_, _) => context.Log.Info(settings.Greeting);
        const int keyboardDevice = 0;
        InputEvents.OnButton += (_, button) =>
        {
            if (settings.LogKeyPresses && button.Device == keyboardDevice && button.Value != 0 && button.HeldDownSecs == 0)
            {
                context.Log.Info($"Keyboard key pressed: {button.IdCode}");
            }
        };
    }
}

public sealed class HelloWorldSettings : IConfiguration
{
    public string Greeting { get; set; } = "Hello world";
    public bool LogKeyPresses { get; set; } = true;
}
