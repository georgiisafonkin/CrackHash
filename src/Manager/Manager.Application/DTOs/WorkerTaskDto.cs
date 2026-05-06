namespace Manager.Application.DTOs;

public class WorkerTaskDto
{
    public Guid RequestId { get; set; }
    public string Hash { get; set; } = string.Empty;
    public string Alphabet { get; set; } = string.Empty;
    public int MaxLength { get; set; }
    public int PartNumber { get; set; }
    public int PartCount { get; set; }
}
