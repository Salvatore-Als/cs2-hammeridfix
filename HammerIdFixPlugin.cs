using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using CounterStrikeSharp.API.Modules.Events;
using CounterStrikeSharp.API.Modules.Timers;
using Microsoft.Extensions.Logging;
using CounterStrikeSharp.API.Modules.Commands;

namespace HammerIdFix;

[MinimumApiVersion(80)]
public class HammerIdFixPlugin : BasePlugin, IPluginConfig<HammerIdFixConfig>
{
    public override string ModuleName => "HammerIdFix";
    public override string ModuleVersion => "1.0.0";
    public override string ModuleAuthor => "Kriax (Credit Poggu for the original C++ code)";
    public override string ModuleDescription => "Fixes hammerids not applying on entities outside of tools";

    public HammerIdFixConfig Config { get; set; } = new();

    public void OnConfigParsed(HammerIdFixConfig config)
    {
        Config = config;
    }

    public override void Load(bool hotReload)
    {
        if (MemoryPatcher.TryApplyPatch(Config.OffsetLinux, Config.OffsetWindows, out string? error))
            Logger.LogInformation("HammerIdFix: Patch applied successfully.");
        else
            Logger.LogError("HammerIdFix: {Error}", error ?? "Unknown error");

        //AddCommand("css_hammerfix_debug", "Debug hammerfix", OnHammerFixDebugCommand);
    }

    private void OnHammerFixDebugCommand(CCSPlayerController? player, CommandInfo command)
    {
        HammerIdFixDebug.LogFuncButtons(Logger);
    }
}
