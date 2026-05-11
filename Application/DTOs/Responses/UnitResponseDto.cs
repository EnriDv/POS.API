namespace POS.API.Application.DTOs.Responses;

public class UnitResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Abbreviation { get; set; }
    public bool IsActive { get; set; }
}
