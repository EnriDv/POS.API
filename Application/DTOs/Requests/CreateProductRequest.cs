namespace POS.API.Application.DTOs.Requests;

public class CreateProductRequest
{
    public required string Name { get; set; }
    public int? CategoryId { get; set; }
    public int? UnitId { get; set; }
    public required decimal Price { get; set; }
    public string? StationCode { get; set; }
}
