using System.ComponentModel.DataAnnotations;

namespace POS.API.Application.DTOs.Requests;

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

