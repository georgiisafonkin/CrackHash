namespace Manager.Application.DTOs;

public class CrackStatusResponseDto
{
    public string Status { get; set; } = string.Empty;
    public List<string>? Data { get; set; }
}
