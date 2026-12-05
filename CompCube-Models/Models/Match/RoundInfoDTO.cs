using CompCube_Models.Models.Map;
using Newtonsoft.Json;

namespace CompCube_Models.Models.Match;

[method: JsonConstructor]
public class RoundInfoDTO(int roundNumber, 
    bool isRedPick, 
    CCBeatmapDataFull beatmap, 
    bool isReplay, 
    float damageMultiplier,
    Score redScore,
    Score blueScore,
    float redHealthPostRound,
    float blueHealthPostRound)
{
    public int roundNumber { get; } = roundNumber;
    public bool isRedPick { get; } = isRedPick;
    public CCBeatmapDataFull beatmap { get; } = beatmap;
    public bool isReplay { get; } = isReplay;
    public float damageMultiplier { get; } = damageMultiplier;
    public Score redScore { get; } = redScore;
    public Score blueScore { get; } = blueScore;
    public float redHealthPostRound { get; } = redHealthPostRound;
    public float blueHealthPostRound { get; } = blueHealthPostRound;
}