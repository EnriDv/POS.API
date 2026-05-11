using POS.API.Application.DTOs.Requests;
using POS.API.Application.DTOs.Responses;
using POS.API.Application.Interfaces;
using POS.API.Infrastructure.Persistence;
using Shared.Core.Exceptions;
using System.Text.Json;

namespace POS.API.Application.Services;

public class PosProductService : IPosProductService
{
    private readonly PosDbContext _context;
    private readonly HttpClient _httpClient;
    private readonly string _inventoryApiBaseUrl = "http://localhost:5026";

    public PosProductService(PosDbContext context, HttpClient httpClient)
    {
        _context = context;
        _httpClient = httpClient;
    }

    private async Task ValidateCompanyExistsAsync(int companyId)
    {
        var company = await _context.Set<dynamic>().FindAsync(companyId);
        if (company == null)
            throw new NotFoundException($"Compañía con ID {companyId} no encontrada.");
    }

    // CATEGORÍAS - Delegadas a Inventario.API
    public async Task<List<CategoryResponseDto>> GetCategoriesAsync(int companyId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_inventoryApiBaseUrl}/api/catalog/company/{companyId}/categories");
            
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    throw new NotFoundException($"No se encontraron categorías para la compañía {companyId}.");
                
                throw new DomainException("Error al conectar con el servicio de inventario.");
            }

            var content = await response.Content.ReadAsStringAsync();
            var categories = JsonSerializer.Deserialize<List<CategoryResponseDto>>(content, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            if (categories == null || categories.Count == 0)
                return new List<CategoryResponseDto>(); // Vacío es válido
                
            return categories;
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<CategoryResponseDto> CreateCategoryAsync(int companyId, CreateCategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("El nombre de la categoría es requerido.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(
                $"{_inventoryApiBaseUrl}/api/catalog/company/{companyId}/categories",
                content);

            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al crear la categoría en el servicio de inventario.");

            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<CategoryResponseDto>(responseContent, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return result ?? throw new DomainException("Respuesta inválida del servidor.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task UpdateCategoryAsync(int companyId, int categoryId, CreateCategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("El nombre de la categoría es requerido.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync(
                $"{_inventoryApiBaseUrl}/api/catalog/company/{companyId}/categories/{categoryId}",
                content);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Categoría con ID {categoryId} no encontrada.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al actualizar la categoría en el servicio de inventario.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task DeleteCategoryAsync(int companyId, int categoryId)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(
                $"{_inventoryApiBaseUrl}/api/catalog/company/{companyId}/categories/{categoryId}");

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Categoría con ID {categoryId} no encontrada.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al eliminar la categoría en el servicio de inventario.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    // UNIDADES DE MEDIDA - Por ahora retornamos listas vacías (endpoint no implementado aún)
    public async Task<List<UnitResponseDto>> GetUnitsAsync(int companyId)
    {
        // TODO: Implementar una vez que Inventario.API tenga endpoint de unidades
        await Task.CompletedTask;
        return new List<UnitResponseDto>();
    }

    public async Task<UnitResponseDto> CreateUnitAsync(int companyId, CreateUnitRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("El nombre de la unidad es requerido.");
        
        // TODO: Implementar
        await Task.CompletedTask;
        throw new DomainException("Funcionalidad de unidades no implementada aún.", "NOT_IMPLEMENTED");
    }

    public async Task UpdateUnitAsync(int companyId, int unitId, CreateUnitRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("El nombre de la unidad es requerido.");
        
        // TODO: Implementar
        await Task.CompletedTask;
        throw new DomainException("Funcionalidad de unidades no implementada aún.", "NOT_IMPLEMENTED");
    }

    public async Task DeleteUnitAsync(int companyId, int unitId)
    {
        // TODO: Implementar
        await Task.CompletedTask;
        throw new DomainException("Funcionalidad de unidades no implementada aún.", "NOT_IMPLEMENTED");
    }

    // PRODUCTOS - Delegados a Inventario.API
    public async Task<List<PosProductResponseDto>> GetProductsAsync(int companyId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_inventoryApiBaseUrl}/api/catalog/company/{companyId}/products");
            
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    throw new NotFoundException($"No se encontraron productos para la compañía {companyId}.");
                
                throw new DomainException("Error al conectar con el servicio de inventario.");
            }

            var content = await response.Content.ReadAsStringAsync();
            var products = JsonSerializer.Deserialize<List<PosProductResponseDto>>(content, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            if (products == null || products.Count == 0)
                return new List<PosProductResponseDto>(); // Vacío es válido
                
            return products;
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<PosProductResponseDto> GetProductAsync(int companyId, int productId)
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_inventoryApiBaseUrl}/api/product/company/{companyId}/{productId}");
            
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Producto con ID {productId} no encontrado.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al conectar con el servicio de inventario.");

            var content = await response.Content.ReadAsStringAsync();
            var product = JsonSerializer.Deserialize<PosProductResponseDto>(content, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return product ?? throw new NotFoundException($"Producto con ID {productId} no encontrado.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task<PosProductResponseDto> CreateProductAsync(int companyId, CreateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("El nombre del producto es requerido.");
        
        if (request.Price <= 0)
            throw new ValidationException("El precio del producto debe ser mayor a 0.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync(
                $"{_inventoryApiBaseUrl}/api/catalog/company/{companyId}/products",
                content);

            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al crear el producto en el servicio de inventario.");

            var responseContent = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<PosProductResponseDto>(responseContent, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            
            return result ?? throw new DomainException("Respuesta inválida del servidor.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task UpdateProductAsync(int companyId, int productId, UpdateProductRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ValidationException("El nombre del producto es requerido.");
        
        if (request.Price <= 0)
            throw new ValidationException("El precio del producto debe ser mayor a 0.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PutAsync(
                $"{_inventoryApiBaseUrl}/api/product/company/{companyId}/{productId}",
                content);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Producto con ID {productId} no encontrado.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al actualizar el producto en el servicio de inventario.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }

    public async Task UpdateProductStatusAsync(int companyId, int productId, UpdateProductStatusRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Status))
            throw new ValidationException("El estado del producto es requerido.");

        try
        {
            var payload = JsonSerializer.Serialize(request, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
            var content = new StringContent(payload, System.Text.Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PatchAsync(
                $"{_inventoryApiBaseUrl}/api/product/company/{companyId}/{productId}/status",
                content);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                throw new NotFoundException($"Producto con ID {productId} no encontrado.");
            
            if (!response.IsSuccessStatusCode)
                throw new DomainException("Error al actualizar el estado del producto.");
        }
        catch (HttpRequestException ex)
        {
            throw new DomainException($"Error de conexión con Inventario.API: {ex.Message}", "SERVICE_UNAVAILABLE");
        }
    }
}
