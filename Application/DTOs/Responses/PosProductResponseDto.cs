namespace POS.API.Application.DTOs.Responses;

public class PosProductResponseDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public int? UnitId { get; set; }
    public string? UnitName { get; set; }
    public decimal Price { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? StationCode { get; set; }
    public DateTime CreatedAt { get; set; }
}
