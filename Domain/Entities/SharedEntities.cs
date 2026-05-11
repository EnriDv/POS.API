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
    public int LocationId { get; set; }
    public string TicketNumber { get; set; } = string.Empty;
    public int? VendorId { get; set; }
    public string? TableCode { get; set; }
    public string Status { get; set; } = string.Empty;

    public virtual Vendor? Vendor { get; set; }
    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();
}

public class TicketItem
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public int ProductId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class Vendor
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool IsWaiter { get; set; } = true;
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
}

public class Payment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public string? PaidBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;
}

public class SalesSetting
{
    public int Id { get; set; }
    public int CompanyId { get; set; }
    public decimal TaxRate { get; set; }
    public string PaymentMethods { get; set; } = "CASH,QR,CARD";
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public virtual Company Company { get; set; } = null!;
}