using POS.API.Application.DTOs.Requests;
using POS.API.Application.DTOs.Responses;
using POS.API.Application.Interfaces;
using Shared.Core.Exceptions;
using System.Text.Json;

namespace POS.API.Application.Services;

public class PosAccountService : IPosAccountService
{
    private readonly HttpClient _httpClient;
    private readonly string _salesApiBaseUrl = "http://localhost:5068";

    public PosAccountService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // ORCHESTRATION CON SALES.API
    // POS.API llama a Sales.API para gestionar Tickets (Accounts)
    // Endpoints en Sales.API:
    // - GET /api/ticket/company/{companyId}/location/{locationId}/active
    // - GET /api/ticket/company/{companyId}/{ticketId}
    // - POST /api/ticket/company/{companyId}
    // - POST /api/ticket/company/{companyId}/{ticketId}/items
    // - PATCH /api/ticket/company/{companyId}/{ticketId}/items/{itemId}/status
    // - POST /api/ticket/company/{companyId}/{ticketId}/checkout
    // - DELETE /api/ticket/company/{companyId}/{ticketId}

    public async Task<List<AccountResponseDto>> GetAccountsAsync(int companyId, int locationId)
    {
        if (companyId <= 0 || locationId <= 0)
            throw new ValidationException("Los IDs de compañía y ubicación son requeridos y deben ser positivos.");

        try
        {
            var response = await _httpClient.GetAsync(
                $"{_salesApiBaseUrl}/api/ticket/company/{companyId}/location/{locationId}/active");

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    return new List<AccountResponseDto>(); // No hay cuentas abiertas, es válido
                
                throw new DomainException("Error al obtener las cuentas del servicio de ventas.");
            }

            var content = await response.Content.ReadAsStringAsync();
            var accounts = JsonSerializer.Deserialize<List<AccountResponseDto>>(content, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return accounts ?? new List<AccountResponseDto>();
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Sales.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<AccountResponseDto> GetAccountAsync(int companyId, int accountId)
    {
        if (companyId <= 0 || accountId <= 0)
            throw new ValidationException("Los IDs de compañía y cuenta son requeridos y deben ser positivos.");

        try
        {
            var response = await _httpClient.GetAsync(
                $"{_salesApiBaseUrl}/api/ticket/company/{companyId}/{accountId}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Cuenta/Ticket con ID {accountId} no encontrada.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al obtener la cuenta del servicio de ventas.");

            var content = await response.Content.ReadAsStringAsync();
            var account = JsonSerializer.Deserialize<AccountResponseDto>(content, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return account ?? throw new NotFoundException($"Cuenta/Ticket con ID {accountId} no encontrada.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Sales.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<AccountResponseDto> CreateAccountAsync(int companyId, int locationId, CreateAccountRequest request)
    {
        if (companyId <= 0 || locationId <= 0)
            throw new ValidationException("Los IDs de compañía y ubicación son requeridos y deben ser positivos.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(
                $"{_salesApiBaseUrl}/api/ticket/company/{companyId}",
                content);

            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al crear la cuenta en el servicio de ventas.");

            var responseContent = await response.Content.ReadAsStringAsync();
            var account = JsonSerializer.Deserialize<AccountResponseDto>(responseContent, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return account ?? throw new DomainException("Respuesta inválida al crear la cuenta.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Sales.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<AccountResponseDto> AssignWaiterAsync(int companyId, int accountId, AssignWaiterRequest request)
    {
        if (companyId <= 0 || accountId <= 0)
            throw new ValidationException("Los IDs de compañía y cuenta son requeridos y deben ser positivos.");
        
        if (request.WaiterId <= 0)
            throw new ValidationException("El ID del mesero es requerido.");

        // TODO: Implementar endpoint en Sales.API para asignar mesero
        await Task.CompletedTask;
        throw new DomainException("Funcionalidad de asignación de mesero no implementada aún.", "NOT_IMPLEMENTED");
    }

    public async Task<AccountResponseDto> AddItemAsync(int companyId, int accountId, AddItemToAccountRequest request)
    {
        if (companyId <= 0 || accountId <= 0)
            throw new ValidationException("Los IDs de compañía y cuenta son requeridos y deben ser positivos.");
        
        if (request.ProductId <= 0)
            throw new ValidationException("El ID del producto es requerido.");
        
        if (request.Quantity <= 0)
            throw new ValidationException("La cantidad debe ser mayor a 0.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(
                $"{_salesApiBaseUrl}/api/ticket/company/{companyId}/{accountId}/items",
                content);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Cuenta/Ticket o Producto no encontrado.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al agregar item a la cuenta en el servicio de ventas.");

            var responseContent = await response.Content.ReadAsStringAsync();
            var account = JsonSerializer.Deserialize<AccountResponseDto>(responseContent, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return account ?? throw new DomainException("Respuesta inválida al agregar item.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Sales.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<CommandResponseDto> SendCommandAsync(int companyId, int accountId, SendCommandRequest request)
    {
        if (companyId <= 0 || accountId <= 0)
            throw new ValidationException("Los IDs de compañía y cuenta son requeridos y deben ser positivos.");
        
        if (request.StationId <= 0)
            throw new ValidationException("El ID de la estación es requerido.");

        // TODO: Implementar orchestration con Sales.API y POS.API para enviar comando
        await Task.CompletedTask;
        throw new DomainException("Funcionalidad de envío de comandos no implementada aún.", "NOT_IMPLEMENTED");
    }

    public async Task<AccountResponseDto> PayAccountAsync(int companyId, int accountId, PayAccountRequest request)
    {
        if (companyId <= 0 || accountId <= 0)
            throw new ValidationException("Los IDs de compañía y cuenta son requeridos y deben ser positivos.");
        
        if (string.IsNullOrWhiteSpace(request.PaymentMethod))
            throw new ValidationException("El método de pago es requerido.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(
                $"{_salesApiBaseUrl}/api/ticket/company/{companyId}/{accountId}/checkout",
                content);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Cuenta/Ticket con ID {accountId} no encontrada.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al procesar el pago en el servicio de ventas.");

            var responseContent = await response.Content.ReadAsStringAsync();
            var account = JsonSerializer.Deserialize<AccountResponseDto>(responseContent, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return account ?? throw new DomainException("Respuesta inválida al procesar pago.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Sales.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task CancelAccountAsync(int companyId, int accountId, CancelAccountRequest request)
    {
        if (companyId <= 0 || accountId <= 0)
            throw new ValidationException("Los IDs de compañía y cuenta son requeridos y deben ser positivos.");

        try
        {
            var response = await _httpClient.DeleteAsync(
                $"{_salesApiBaseUrl}/api/ticket/company/{companyId}/{accountId}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Cuenta/Ticket con ID {accountId} no encontrada.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al cancelar la cuenta en el servicio de ventas.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Sales.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<CommandResponseDto> ReprintCommandAsync(int companyId, int accountId, int commandId)
    {
        if (companyId <= 0 || accountId <= 0 || commandId <= 0)
            throw new ValidationException("Los IDs de compañía, cuenta y comando son requeridos y deben ser positivos.");

        // TODO: Implementar reimpresión de comandos
        await Task.CompletedTask;
        throw new DomainException("Funcionalidad de reimpresión de comandos no implementada aún.", "NOT_IMPLEMENTED");
    }
}
