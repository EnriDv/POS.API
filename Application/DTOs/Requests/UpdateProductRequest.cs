namespace POS.API.Application.DTOs.Requests;

public class UpdateProductRequest
{
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int? CategoryId { get; set; }
    public string? StationCode { get; set; }
}
