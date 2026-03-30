namespace POS.API.Domain.Entities;

// --- PROPIEDAD DE INVENTORY ---
public class Company
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Location
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class Product
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
}

// --- PROPIEDAD DE SALES ---
public class Ticket
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public string? TableCode { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class TicketItem
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int ProductId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}