using CompCube_Models.Models.ClientData;
using Newtonsoft.Json;

namespace CompCube_Models.Models.Match;

[method: JsonConstructor]
public class MatchInfoDTO(
    string guid,
    UserProfileFull redUserProfile,
    UserProfileFull blueUserProfile,
    MatchHandDTO redHandData,
    MatchHandDTO blueHandData,
    bool unfinished,
    int eloTransfer,
    DateTimeOffset startTime,
    RoundInfoDTO[] rounds)
{
    public string guid { get; } = guid;
    public UserProfileFull redUserProfile { get; } = redUserProfile;
    public UserProfileFull blueUserProfile { get; } = blueUserProfile;
    
    public MatchHandDTO redHandData { get; } = redHandData;
    public MatchHandDTO blueHandData { get; } = blueHandData;
    
    public bool unfinished { get; } = unfinished;
    public int eloTransfer { get; } = eloTransfer;
    public DateTimeOffset startTime { get; } = startTime;
    public RoundInfoDTO[] rounds { get; } = rounds;
}