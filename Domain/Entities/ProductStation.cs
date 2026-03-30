namespace POS.API.Domain.Entities;

public class ProductStation
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public int ProductId { get; set; }
    public int StationId { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
    public virtual CommandStation Station { get; set; } = null!;
}