namespace POS.API.Domain.Entities;

public class CommandItem
{
    public int Id { get; set; }
    public int CommandId { get; set; }
    public int TicketItemId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 0;
    public string Status { get; set; } = "PENDING";
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Command Command { get; set; } = null!;
    public virtual TicketItem TicketItem { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}