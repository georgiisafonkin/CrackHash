namespace Manager.Domain.Entities;

public class CrackRequest
{
    public Guid RequestId { get; set; }
    public string Hash { get; set; } = string.Empty;
    public int MaxLength { get; set; }
    public CrackRequestStatus Status { get; set; }
    public List<string>? FoundStrings { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Dictionary<int, bool> PartStatuses { get; set; } = new();
}

public enum CrackRequestStatus
{
    InProgress,
    Ready,
    Error
}
