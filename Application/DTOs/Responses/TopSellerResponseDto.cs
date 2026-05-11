namespace POS.API.Application.DTOs.Responses;

public class TopSellerResponseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int SalesCount { get; set; }
    public decimal TotalSold { get; set; }
}
