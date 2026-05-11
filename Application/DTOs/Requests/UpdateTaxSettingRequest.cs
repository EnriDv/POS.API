namespace POS.API.Application.DTOs.Requests;

public class UpdateTaxSettingRequest
{
    public required decimal TaxRate { get; set; }
}
