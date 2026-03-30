using System.ComponentModel.DataAnnotations;

namespace POS.API.Application.DTOs;

public class CreateCommandStationRequest
{
    [Required] public string Code { get; set; } = string.Empty;
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public string StationType { get; set; } = "KITCHEN"; // KITCHEN, BAR, OTHER
    public string? Description { get; set; }
}

public class CreateProductStationRequest
{
    [Required] public int ProductId { get; set; }
    [Required] public int StationId { get; set; }
}

public class SendCommandRequest
{
    [Required] public int LocationId { get; set; }
    [Required] public int TicketId { get; set; }
    [Required] public int StationId { get; set; }
    public bool IsReorder { get; set; } = false;

    [Required, MinLength(1)]
    public List<AddCommandItemRequest> Items { get; set; } = new();
}

public class AddCommandItemRequest
{
    [Required] public int TicketItemId { get; set; }
    [Required] public int ProductId { get; set; }
    public decimal Quantity { get; set; } = 1;
    public string? Notes { get; set; }
}

public class UpdateCommandStatusRequest
{
    [Required] public string Status { get; set; } = string.Empty; // PENDING, IN_PROGRESS, READY, CANCELLED
}

public class UpdateCommandItemStatusRequest
{
    [Required] public string Status { get; set; } = string.Empty; // PENDING, PREPARING, READY, CANCELLED
}