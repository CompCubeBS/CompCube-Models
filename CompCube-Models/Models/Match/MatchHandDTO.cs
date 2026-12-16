using CompCube_Models.Models.Map;
using Newtonsoft.Json;

namespace CompCube_Models.Models.Match;

[method: JsonConstructor]
public class MatchHandDTO(CCBeatmapDataFull[] initialHand, CCBeatmapDataFull[]? finalHand)
{
    [JsonProperty("initialHand")]
    public readonly CCBeatmapDataFull[] InitialHand = initialHand;
    
    [JsonProperty("finalHand")]
    public readonly CCBeatmapDataFull[]? FinalHand = finalHand;
    
    [JsonProperty("discards")]
    public readonly CCBeatmapDataFull[] Discards = initialHand.Where(i => !finalHand?.Select(j => j.Guid).Contains(i.Guid) ?? false).ToArray();
}