using System;
using System.Linq;
using HarmonyLib;
using LabApi.Features;
using LabApi.Features.Console;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;

namespace KnowYourCoroutines;

public class Core : Plugin
{
    public override string Name => "KnowYourCoroutines";
    public override string Description => "Useful commands for debugging coroutines";
    public override string Author => "CosmosZvezdochkin";
    public override Version Version => new(1, 1, 1);
    public override Version RequiredApiVersion => new(LabApiProperties.CompiledVersion);
    
    internal static Core Singleton;

    internal Config Config;
    
    private bool _hasValidConfigs;
    private Harmony _harmony;
    
    public override void Enable()
    {
        if (!_hasValidConfigs)
        {
            Logger.Error("Invalid config file!");
            return;
        }
        
        if (Config.PatchMethods) 
            PatchMethods();
        
        Singleton = this;
    }

    public override void Disable()
    {
        UnpatchMethods();
        
        Singleton = null;
    }

    public override void LoadConfigs()
    {
        base.LoadConfigs();

        _hasValidConfigs = this.TryLoadConfig("config.yml", out Config);
    }

    private void PatchMethods()
    {
        _harmony ??= new Harmony($"{Author}.{Name}.{DateTime.Now.Ticks}");

        try
        {
            _harmony.PatchAll();
        }
        catch (Exception ex)
        {
            Logger.Error($"Error occured while patching methods:\n{ex}");
        }
        
        Logger.Info($"Successfully patched {_harmony.GetPatchedMethods()?.Count() ?? 0} method(-s)");
    }

    private void UnpatchMethods()
    {
        _harmony?.UnpatchAll();

        _harmony = null;
    }
}