namespace Manager.Application.DTOs;

public class WorkerResultDto
{
    public Guid RequestId { get; set; }
    public int PartNumber { get; set; }
    public List<string> Found { get; set; } = new();
}
