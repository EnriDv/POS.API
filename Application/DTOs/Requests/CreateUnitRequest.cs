namespace POS.API.Application.DTOs.Requests;

public class CreateUnitRequest
{
    public required string Name { get; set; }
    public string? Abbreviation { get; set; }
}
