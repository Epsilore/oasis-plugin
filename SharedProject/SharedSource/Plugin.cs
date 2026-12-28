using Barotrauma;
using Barotrauma.Plugins;
using Microsoft.Xna.Framework;

namespace oasis-plugin;

public partial class Plugin : IBarotraumaPlugin
{
    public static readonly IDebugConsole DebugConsole = PluginServiceProvider.GetService<IDebugConsole>();
    public static readonly IItemComponentRegistrar ItemComponentRegistrar =
        PluginServiceProvider.GetService<IItemComponentRegistrar>();

    public void Init()
    {
        DebugConsole.NewMessage("Plugin loaded", Color.Lime);

        InitProjectSpecific();

        ItemComponentRegistrar.RegisterItemComponent<PropelledMissile>();
    }

    public partial void InitProjectSpecific();

    public void Dispose() 
    { 
        DebugConsole.NewMessage("Plugin unloaded", Color.Red); 
    }

    public void OnContentLoaded()
    {
        
    }
}