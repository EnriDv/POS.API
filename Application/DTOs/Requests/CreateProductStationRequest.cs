using System.ComponentModel.DataAnnotations;

namespace POS.API.Application.DTOs.Requests;

public class CreateProductStationRequest
{
    [Required] public int ProductId { get; set; }
    [Required] public int StationId { get; set; }
}
