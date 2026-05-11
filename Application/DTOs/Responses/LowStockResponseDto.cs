namespace POS.API.Application.DTOs.Responses;

public class LowStockResponseDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
