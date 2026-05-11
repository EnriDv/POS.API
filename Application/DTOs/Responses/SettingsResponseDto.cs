namespace POS.API.Application.DTOs.Responses;

public class SettingsResponseDto
{
    public decimal TaxRate { get; set; }
    public string PaymentMethods { get; set; } = string.Empty;
}
