using CounterStrikeSharp.API.Core;
using System.Text.Json.Serialization;

namespace HammerIdFix;

public class HammerIdFixConfig : BasePluginConfig
{
    [JsonPropertyName("offset_linux")]
    public int OffsetLinux { get; set; } = 117;

    [JsonPropertyName("offset_windows")]
    public int OffsetWindows { get; set; } = 118;
}
