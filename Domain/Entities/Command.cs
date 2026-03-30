namespace POS.API.Domain.Entities;

public class Command
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int LocationId { get; set; }
    public int TicketId { get; set; }
    public int StationId { get; set; }
    public string CommandNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "PENDING"; // PENDING, IN_PROGRESS, READY, CANCELLED
    public bool IsReorder { get; set; } = false;
    public DateTime CreatedAt { get; set; }
    public DateTime? SentAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
    public virtual Location Location { get; set; } = null!;
    public virtual Ticket Ticket { get; set; } = null!;
    public virtual CommandStation Station { get; set; } = null!;
    public virtual ICollection<CommandItem> Items { get; set; } = new List<CommandItem>();
}