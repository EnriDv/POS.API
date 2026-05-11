namespace POS.API.Application.DTOs.Responses;

public class AccountResponseDto
{
    public int Id { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public int? WaiterId { get; set; }
    public string? WaiterName { get; set; }
    public string? TableCode { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal Tax { get; set; }
    public decimal Total { get; set; }
    public List<AccountItemResponseDto> Items { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}

public class AccountItemResponseDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
}
