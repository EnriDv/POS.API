using System.ComponentModel.DataAnnotations;

namespace POS.API.Application.DTOs.Requests;

public class CreateCommandStationRequest
{
    [Required] public string Code { get; set; } = string.Empty;
    [Required] public string Name { get; set; } = string.Empty;
    [Required] public string StationType { get; set; } = "KITCHEN"; // KITCHEN, BAR, OTHER
    public string? Description { get; set; }
}
