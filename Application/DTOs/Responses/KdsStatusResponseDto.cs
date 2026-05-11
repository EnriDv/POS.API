namespace POS.API.Application.DTOs.Responses;

public class KdsStatusResponseDto
{
    public int PendingCount { get; set; }
    public int PreparingCount { get; set; }
    public int ReadyCount { get; set; }
}
