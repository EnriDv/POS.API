using POS.API.Application.DTOs.Responses;
using POS.API.Application.Interfaces;
using Shared.Core.Exceptions;
using System.Text.Json;

namespace POS.API.Application.Services;

public class PosDashboardService : IPosDashboardService
{
    private readonly HttpClient _httpClient;
    private readonly string _inventoryApiBaseUrl = "http://localhost:5026";

    public PosDashboardService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<DashboardResponseDto> GetDailySalesAsync(int companyId, int locationId, DateTime? date = null)
    {
        if (companyId <= 0 || locationId <= 0)
            throw new ValidationException("Los IDs de compañía y ubicación son requeridos y deben ser positivos.");

        // TODO: Implementar lógica de aggregación de datos de Sales.API
        // Por ahora retornamos un placeholder
        await Task.CompletedTask;
        
        return new DashboardResponseDto
        {
            TotalSold = 0,
            TicketCount = 0,
            AverageTicket = 0
        };
    }

    public async Task<List<TopSellerResponseDto>> GetTopSellersAsync(int companyId, int locationId, int take = 10)
    {
        if (companyId <= 0 || locationId <= 0)
            throw new ValidationException("Los IDs de compañía y ubicación son requeridos y deben ser positivos.");
        
        if (take <= 0 || take > 100)
            throw new ValidationException("El parámetro 'take' debe estar entre 1 y 100.");

        try
        {
            // TODO: Llamar a Sales.API para obtener vendedores
            // GET /api/business/company/{companyId}/vendors?top={take}
            // Por ahora retornamos lista vacía (es válido si no hay datos)
            
            return new List<TopSellerResponseDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error al obtener datos de vendedores: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<List<LowStockResponseDto>> GetLowStockAsync(int companyId)
    {
        if (companyId <= 0)
            throw new ValidationException("El ID de compañía es requerido y debe ser positivo.");

        try
        {
            // Llamar a Inventory.API para obtener productos con bajo stock
            var response = await _httpClient.GetAsync(
                $"{_inventoryApiBaseUrl}/api/inventory/company/{companyId}/low-stock");

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return new List<LowStockResponseDto>(); // No hay productos con bajo stock, es válido
                
                throw new DomainException("Error al obtener productos con bajo stock.");
            }

            var content = await response.Content.ReadAsStringAsync();
            var lowStockItems = JsonSerializer.Deserialize<List<LowStockResponseDto>>(content, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return lowStockItems ?? new List<LowStockResponseDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<KdsStatusResponseDto> GetKdsStatusAsync(int companyId, int locationId)
    {
        if (companyId <= 0 || locationId <= 0)
            throw new ValidationException("Los IDs de compañía y ubicación son requeridos y deben ser positivos.");

        try
        {
            // TODO: Implementar llamada a Sales.API para obtener estado de comandos
            // GET /api/command/company/{companyId}/location/{locationId}/status
            
            // Por ahora retornamos un placeholder
            return new KdsStatusResponseDto
            {
                PendingCount = 0,
                PreparingCount = 0,
                ReadyCount = 0
            };
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error al obtener estado del KDS: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }
}
