using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.API.Application.DTOs.Requests;
using POS.API.Application.Interfaces;

namespace POS.API.Presentation.Controllers;

[ApiController]
[Route("api/v1/pos")]
[ApiExplorerSettings(IgnoreApi = true)]
public class PosProductController : ControllerBase
{
    private readonly IPosProductService _service;

    public PosProductController(IPosProductService service) => _service = service;

    private int GetCompanyIdFromHeader()
    {
        var header = Request.Headers["X-Company-Id"].ToString();
        return int.TryParse(header, out var companyId) ? companyId : throw new InvalidOperationException("X-Company-Id header is required");
    }

    // CATEGORÍAS
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories()
        => Ok(await _service.GetCategoriesAsync(GetCompanyIdFromHeader()));

    [HttpPost("categories")]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequest request)
        => CreatedAtAction(nameof(GetCategories), await _service.CreateCategoryAsync(GetCompanyIdFromHeader(), request));

    [HttpPut("categories/{categoryId}")]
    public async Task<IActionResult> UpdateCategory(int categoryId, [FromBody] CreateCategoryRequest request)
    {
        await _service.UpdateCategoryAsync(GetCompanyIdFromHeader(), categoryId, request);
        return Ok();
    }

    [HttpDelete("categories/{categoryId}")]
    public async Task<IActionResult> DeleteCategory(int categoryId)
    {
        await _service.DeleteCategoryAsync(GetCompanyIdFromHeader(), categoryId);
        return NoContent();
    }

    // UNIDADES DE MEDIDA
    [HttpGet("units")]
    public async Task<IActionResult> GetUnits()
        => Ok(await _service.GetUnitsAsync(GetCompanyIdFromHeader()));

    [HttpPost("units")]
    public async Task<IActionResult> CreateUnit([FromBody] CreateUnitRequest request)
        => CreatedAtAction(nameof(GetUnits), await _service.CreateUnitAsync(GetCompanyIdFromHeader(), request));

    [HttpPut("units/{unitId}")]
    public async Task<IActionResult> UpdateUnit(int unitId, [FromBody] CreateUnitRequest request)
    {
        await _service.UpdateUnitAsync(GetCompanyIdFromHeader(), unitId, request);
        return Ok();
    }

    [HttpDelete("units/{unitId}")]
    public async Task<IActionResult> DeleteUnit(int unitId)
    {
        await _service.DeleteUnitAsync(GetCompanyIdFromHeader(), unitId);
        return NoContent();
    }

    // PRODUCTOS
    [HttpGet("products")]
    public async Task<IActionResult> GetProducts()
        => Ok(await _service.GetProductsAsync(GetCompanyIdFromHeader()));

    [HttpGet("products/{productId}")]
    public async Task<IActionResult> GetProduct(int productId)
        => Ok(await _service.GetProductAsync(GetCompanyIdFromHeader(), productId));

    [HttpPost("products")]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductRequest request)
        => CreatedAtAction(nameof(GetProduct), await _service.CreateProductAsync(GetCompanyIdFromHeader(), request));

    [HttpPut("products/{productId}")]
    public async Task<IActionResult> UpdateProduct(int productId, [FromBody] UpdateProductRequest request)
    {
        await _service.UpdateProductAsync(GetCompanyIdFromHeader(), productId, request);
        return Ok();
    }

    [HttpPatch("products/{productId}/status")]
    public async Task<IActionResult> UpdateProductStatus(int productId, [FromBody] UpdateProductStatusRequest request)
    {
        await _service.UpdateProductStatusAsync(GetCompanyIdFromHeader(), productId, request);
        return NoContent();
    }
}
