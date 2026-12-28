using CompCube_Models.Models.ClientData;
using Newtonsoft.Json;

namespace CompCube_Server.Models.CompCube_Models.Models.Report;

[method: JsonConstructor]
public class PlayerReportDTO(string guid, 
    string reporterGuid, 
    string targetGuid,
    DateTimeOffset timeStamp,
    string source,
    string reason,
    string? associatedMatchGuid,
    PlayerReportDTO.ReportActionStatus status)
{
    public string Guid { get; } = guid;
    public string ReporterGuid { get; } = reporterGuid;
    public string TargetGuid { get; } = targetGuid;
    public DateTimeOffset Timestamp { get; } = timeStamp;
    public string Source { get; } = source;
    public string Reason { get; } = reason;
    public string? AssociatedMatchGuid { get; } = associatedMatchGuid;
    public PlayerReportDTO.ReportActionStatus Status { get; } = status;

    public enum ReportActionStatus
    {
        ActionTaken,
        NoActionTaken,
        Unresolved
    }
}