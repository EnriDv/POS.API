namespace POS.API.Application.DTOs.Responses;

public class CommandResponseDto
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int StationId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string CommandNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public bool IsReorder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<CommandItemResponseDto> Items { get; set; } = new();
}

public class CommandItemResponseDto
{
    public int Id { get; set; }
    public int TicketItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
}
