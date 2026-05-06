namespace Manager.Application.DTOs;

public class CrackHashRequestDto
{
    public string Hash { get; set; } = string.Empty;
    public int MaxLength { get; set; }
}
