namespace POS.API.Application.DTOs.Requests;

public class CreateAccountRequest
{
    public string? TableCode { get; set; }
    public string? ServiceType { get; set; } = "DINE_IN";
}
