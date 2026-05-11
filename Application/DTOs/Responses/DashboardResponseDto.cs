namespace POS.API.Application.DTOs.Responses;

public class DashboardResponseDto
{
    public decimal TotalSold { get; set; }
    public int TicketCount { get; set; }
    public decimal AverageTicket { get; set; }
}
