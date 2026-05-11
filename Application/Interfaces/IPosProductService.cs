using POS.API.Application.DTOs.Requests;
using POS.API.Application.DTOs.Responses;

namespace POS.API.Application.Interfaces;

public interface IPosProductService
{
    // Categorías
    Task<List<CategoryResponseDto>> GetCategoriesAsync(int companyId);
    Task<CategoryResponseDto> CreateCategoryAsync(int companyId, CreateCategoryRequest request);
    Task UpdateCategoryAsync(int companyId, int categoryId, CreateCategoryRequest request);
    Task DeleteCategoryAsync(int companyId, int categoryId);

    // Unidades de Medida
    Task<List<UnitResponseDto>> GetUnitsAsync(int companyId);
    Task<UnitResponseDto> CreateUnitAsync(int companyId, CreateUnitRequest request);
    Task UpdateUnitAsync(int companyId, int unitId, CreateUnitRequest request);
    Task DeleteUnitAsync(int companyId, int unitId);

    // Productos
    Task<List<PosProductResponseDto>> GetProductsAsync(int companyId);
    Task<PosProductResponseDto> GetProductAsync(int companyId, int productId);
    Task<PosProductResponseDto> CreateProductAsync(int companyId, CreateProductRequest request);
    Task UpdateProductAsync(int companyId, int productId, UpdateProductRequest request);
    Task UpdateProductStatusAsync(int companyId, int productId, UpdateProductStatusRequest request);
}
