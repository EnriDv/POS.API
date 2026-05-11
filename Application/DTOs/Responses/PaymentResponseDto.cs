namespace POS.API.Application.DTOs.Responses;

public class PaymentResponseDto
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string? Reference { get; set; }
    public DateTime CreatedAt { get; set; }
}
