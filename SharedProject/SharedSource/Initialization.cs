using MoonSharp.Interpreter;

namespace Neurotrauma;

public partial class Initialization : IAssemblyPlugin
{
    public static Initialization Instance { get; private set; } = null!;

    public IConfigService ConfigService { get; set; } = null!;
    public IEventService EventService { get; set; } = null!;
    public IPluginManagementService PluginService { get; set; } = null!;
    public ILoggerService LoggerService { get; set; } = null!;
    public ILuaScriptManagementService luaScriptManagementService = LuaCsSetup.Instance.LuaScriptManagementService;
    public IConsoleCommandsService ConsoleCommandsService { get; set; } = null!;

    public static NTAfflictions.NTAfflictionsLoader NTAfflLoader = new NTAfflictions.NTAfflictionsLoader(NTInfo.Name);
    public static NTItems.NTItemFunctionLoader NTItemsLoader = new NTItems.NTItemFunctionLoader(NTInfo.Name);
    public static NTStats.NTStatLoader NTStatsLoader = new NTStats.NTStatLoader(NTInfo.Name);

    public static ContentPackage? NeurotraumaContentPackage;
    public static string? NeurotraumaModDir;

    private Harmony? harmony;

    [MoonSharpHidden]
    public void Initialize()
    {
        Instance = this;

        LuaCompat.RegisterTypes();

        PluginService!.TryGetPackageForPlugin<Initialization>(out NeurotraumaContentPackage);
        NeurotraumaModDir = Path.GetDirectoryName(NeurotraumaContentPackage.Path.ToString());

        harmony = new Harmony("Neurotrauma");
        harmony.PatchAll();

        if (HF.GameIsMultiplayer())
        {
#if SERVER
            InitializeShared();
#endif
        }

        if (HF.GameIsSingleplayer())
        {
            InitializeShared();
        }
    }

    // Initialize Shared functions.
    [MoonSharpHidden]
    public void InitializeShared()
    {
        NTAfflictionsToAdd.AddAfflictions();
        NTStats.DefineAllStats();
        NTItemsData.DefineAllItems();

#if SERVER
        NTConfig.RegisterPresetCommands();
#endif
    }

    public void PreInitPatching()
    {
    }

    // Unload certain parts of the mod.
    [MoonSharpHidden]
    public void Dispose()
    {
#if CLIENT
        _32xStacksCompatibility.ClientUnregister();
#endif
        harmony?.UnpatchSelf();
        DisposeProjectSpecific();

        Instance = null!;
    }

    public partial void DisposeProjectSpecific();

    [MoonSharpHidden]
    public void OnLoadCompleted()
    {
        // Shared Scripts
        NTConfigData.Register();
        NTConfig.LoadStartupPreset();

        // Apply 32x stacks compatability if the package is enabled
        _32xStacksCompatibility.Register();

        // Serverside code that ALSO runs in Singleplayer
        if (HF.GameIsMultiplayer())
        {
#if SERVER
            OnLoadCompletedShared();
#endif
        }

        if (HF.GameIsSingleplayer())
        {
            OnLoadCompletedShared();
        }

        // Client / Server specific code.
        InitProjectSpecific();
    }

    public partial void InitProjectSpecific();

    [MoonSharpHidden]
    public void OnLoadCompletedShared()
    {
        // Initialize all Neurotrauma hooks.
        Hooks.Register();
        NTInfo.PrintNTInitInfo();
        DynamicItems.InitDynamicItems(); // Add the DynamicItems hooks
        NTHumanOptimizer.AddOptimizations(); // Add our optimizations
        NTCommands.AddCommands();
        OnDamaged.InitializeOnDamagedMethods(); // Add OnDamaged patches
        ConsentRequiredInit.OnLoaded();

        //BotTreatment.InitBotTreatment(); // Bot Treatment code
    }
}
