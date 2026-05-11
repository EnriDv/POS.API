using POS.API.Application.DTOs.Requests;
using POS.API.Application.DTOs.Responses;
using POS.API.Application.Interfaces;
using POS.API.Infrastructure.Persistence;
using Shared.Core.Exceptions;
using System.Text.Json;

namespace POS.API.Application.Services;

public class PosSettingsService : IPosSettingsService
{
    private readonly PosDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly string _salesApiBaseUrl = "http://localhost:5068";

    public PosSettingsService(PosDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
    }

    public async Task<SettingsResponseDto> GetSettingsAsync(int companyId)
    {
        if (companyId <= 0)
            throw new ValidationException("El ID de la compañía es inválido.");

        try
        {
            var response = await _httpClient.GetAsync($"{_salesApiBaseUrl}/api/salessetting/company/{companyId}");
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Configuración no encontrada para la compañía {companyId}.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al obtener la configuración del servicio de ventas.");

            var content = await response.Content.ReadAsStringAsync();
            var settings = JsonSerializer.Deserialize<SettingsResponseDto>(content, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return settings ?? throw new DomainException("Respuesta inválida del servidor de configuración.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Sales.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<SettingsResponseDto> UpdateTaxRateAsync(int companyId, UpdateTaxSettingRequest request)
    {
        if (companyId <= 0)
            throw new ValidationException("El ID de la compañía es inválido.");
        
        if (request.TaxRate < 0 || request.TaxRate > 100)
            throw new ValidationException("La tasa de impuesto debe estar entre 0 y 100.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync($"{_salesApiBaseUrl}/api/salessetting/company/{companyId}", content);
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Configuración no encontrada para la compañía {companyId}.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al actualizar la configuración en el servicio de ventas.");

            var responseContent = await response.Content.ReadAsStringAsync();
            var settings = JsonSerializer.Deserialize<SettingsResponseDto>(responseContent, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return settings ?? throw new DomainException("Respuesta inválida del servidor.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Sales.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }
}
