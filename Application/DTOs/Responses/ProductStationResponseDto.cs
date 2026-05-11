namespace POS.API.Application.DTOs.Responses;

public class ProductStationResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
