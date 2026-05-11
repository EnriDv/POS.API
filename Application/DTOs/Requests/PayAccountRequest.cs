namespace POS.API.Application.DTOs.Requests;

public class PayAccountRequest
{
    public required string PaymentMethod { get; set; }
    public string? Reference { get; set; }
}
