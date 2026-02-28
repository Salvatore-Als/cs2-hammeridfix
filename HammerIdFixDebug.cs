using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using Microsoft.Extensions.Logging;

namespace HammerIdFix;

public static class HammerIdFixDebug
{
    public static void LogFuncButtons(ILogger logger)
    {
        try
        {
            var buttons = Utilities.FindAllEntitiesByDesignerName<CBaseEntity>("func_button");
            int count = 0;
        
            foreach (var entity in buttons)
            {
                if (entity == null || !entity.IsValid)
                    continue;

                string name = entity.Entity?.Name ?? "(no name)";
                string designerName = entity.DesignerName;
                string hammerId = entity.UniqueHammerID ?? "(no hammer id)";
                uint index = entity.Index;

                logger.LogInformation($"[HammerIdFix Debug] func_button | Index={index} | Nom=\"{name}\" | DesignerName=\"{designerName}\" | HammerId=\"{hammerId}\"");

                count++;
            }

            logger.LogInformation($"[HammerIdFix Debug] Total func_button found : {count}");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "[HammerIdFix Debug] Error listing func_button");
        }
    }
}
