using Newtonsoft.Json;

namespace CompCube_Models.Models.ClientData;

[method: JsonConstructor]
public class UserProfileFull(
    string guid,
    string username, 
    string platformId, 
    string? beatKhanaId, 
    string avatarUrl, 
    string country,
    Flair[] flairs, 
    string[] permissions,
    bool banned, 
    DateTimeOffset? lastPlayed, 
    DateTimeOffset joinDate, 
    DateTimeOffset lastUpdated,
    CompetitiveInfo[] allCompetitiveData)
{
    [JsonProperty("guid")]
    public string Guid { get; private set; } = guid;
    
    [JsonProperty("username")]
    public string Username { get; private set; } = username;

    [JsonProperty("platformId")]
    public string PlatformId { get; private set; } = platformId;
    
    [JsonProperty("beatKhanaId")]
    public string? BeatKhanaId { get; private set; } = beatKhanaId;

    [JsonProperty("avatarUrl")]
    public string AvatarUrl { get; private set; } = avatarUrl;
    
    [JsonProperty("country")]
    public string Country { get; private set; } = country;

    [JsonProperty("flair")]
    public Flair[] Flairs { get; private set; } = flairs;
    
    [JsonProperty("permissions")]
    public string[] Permissions { get; private set; } = permissions;

    [JsonProperty("banned")]
    public bool Banned { get; private set; } = banned;
    
    [JsonProperty("competetiveData")]
    public CompetitiveInfo[] AllCompetitiveData { get; private set; } = allCompetitiveData;

    [JsonProperty("lastPlayed")]
    public DateTimeOffset? LastPlayed { get; private set; } = lastPlayed;
    
    [JsonProperty("lastUpdated")]
    public DateTimeOffset LastUpdated { get; private set; } = lastUpdated;
    
    [JsonProperty("joinDate")]
    public DateTimeOffset JoinDate { get; private set; } = joinDate;
}