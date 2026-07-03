using System.Text.Json.Serialization;

namespace ClassBar.Actions.Settings;

public class IslandSyncingSwitchSettings
{
    [JsonPropertyName("island_syncing")]
    public bool IslandSyncing { get; set; }
}