using Barotrauma;
using Barotrauma.Extensions;
using Barotrauma.Plugins;
using Microsoft.Xna.Framework;
using System.Reflection;

namespace HomeAndHarbor;

public partial class Plugin : IBarotraumaPlugin
{
    public static readonly Assembly DlcAssembly = typeof(Plugin).Assembly;

    public enum NetworkHeaders
    {
        UpdatePersistentOutpostData,
        // Outpost Building
        RenameOutpost,
        AddOutpostModule,
        RemoveOutpostModule,
        MoveOutpostModule,
        MovePendingModule,
        CancelOutpostModuleRemoval,
        CancelOutpostModuleAddition,
        OutpostModuleChanges,
        SetOutpostOwnership,
        SwapOutpostItem,
        UpdateItemSwapStorage,
        SyncItemSwapStorage,
        SaveAndReloadLevel,
        // Dwellers
        AddDweller,
        RemoveDweller,
        AssignDwellerToWorkstation,
        SetDwellerWorkAvailability,
        MoveDwellerToCrew,
        MoveCrewToDweller,
        //resources
        UpdateResources,
        //outpost management
        OpenOutpostManagementUI,
        OpenCampaignInteraction,
        ShowOutpostMessage,
        //research
        UpdateResearch,
        SyncResearch,
        ClientSetResearch,
        UpdateShortcutsUnlocked,
        RequestCatalog,
        TriggerEnding
    }

    public void Init()
    {
        DebugConsole.NewMessage("DLC loaded", Color.Lime);

#if DEBUG
        DebugConsole.RegisterCommand(
            command: "testunloading",
            helpMessage: "Adds a property to the current campaign which would prevent unloading if there is a bug.",
            flags: CommandFlags.DoNotRelayToServer,
            onCommandExecuted: OnTestUnloadingCommandExecuted);

        DebugConsole.RegisterCommand(
            command: "modcrashtest",
            helpMessage: "Crash the game.",
            flags: CommandFlags.DoNotRelayToServer,
            onCommandExecuted: static args => throw new NullReferenceException());
#endif

        ContentFileRegistrar.RegisterContentFile<ExampleContentFile>();

        GameNetwork.RegisterNetworkHeaders<NetworkHeaders>();
        GameNetwork.RegisterAllStaticHandlers();

        ItemComponentRegistrar.RegisterAllItemComponents();

        InitProjectSpecific();
        ConstructorHelper.RunConstructors();

        GCHelper.RegisterForWatch(this, "Home & Harbor plugin");
    }

    public void OnContentLoaded()
    {

        //rough check for vanilla modules the player can see on the outpost management UI after taking over an outpost
        // - lets make sure those have a PurchaseableModule definition to get them to show correctly
    }

    partial void InitProjectSpecific();

    /// <summary>
    /// A class that prevents the assembly from being unloaded
    /// if it is loaded into the game and the appropriate object
    /// is not cleaned up.
    /// </summary>
    private sealed class UnloadPreventer
    {
        public UnloadPreventer()
            => GCHelper.RegisterForWatch(this);
    }

    private void OnTestUnloadingCommandExecuted(string[] args)
    {
        if (GameMain.GameSession?.Campaign is not { } campaign)
        {
            DebugConsole.ThrowError("No campaign running.");
            return;
        }

        campaign.UnloadChecker = new UnloadPreventer();
        DebugConsole.NewMessage("OK", Color.Green);
    }

    public void Dispose()
    {
        DebugConsole.NewMessage("Plugin unloaded", Color.Red);
    }
}
