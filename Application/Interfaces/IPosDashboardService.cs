using POS.API.Application.DTOs.Responses;

namespace POS.API.Application.Interfaces;

public interface IPosDashboardService
{
    Task<DashboardResponseDto> GetDailySalesAsync(int companyId, int locationId, DateTime? date = null);
    Task<List<TopSellerResponseDto>> GetTopSellersAsync(int companyId, int locationId, int take = 10);
    Task<List<LowStockResponseDto>> GetLowStockAsync(int companyId);
    Task<KdsStatusResponseDto> GetKdsStatusAsync(int companyId, int locationId);
}
