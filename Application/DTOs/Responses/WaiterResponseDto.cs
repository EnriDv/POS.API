namespace POS.API.Application.DTOs.Responses;

public class WaiterResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
