namespace POS.API.Domain.Entities;

public class CommandStation
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string StationType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
    public virtual ICollection<ProductStation> ProductStations { get; set; } = new List<ProductStation>();
    public virtual ICollection<Command> Commands { get; set; } = new List<Command>();
}