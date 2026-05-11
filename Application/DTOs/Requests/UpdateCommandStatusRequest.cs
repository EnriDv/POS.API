using System.ComponentModel.DataAnnotations;

namespace POS.API.Application.DTOs.Requests;

public class UpdateCommandStatusRequest
{
    [Required] public string Status { get; set; } = string.Empty; // PENDING, IN_PROGRESS, READY, CANCELLED
}
