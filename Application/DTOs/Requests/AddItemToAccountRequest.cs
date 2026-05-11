namespace POS.API.Application.DTOs.Requests;

public class AddItemToAccountRequest
{
    public required int ProductId { get; set; }
    public required decimal Quantity { get; set; }
    public string? Notes { get; set; }
}
