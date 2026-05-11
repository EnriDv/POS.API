namespace POS.API.Application.DTOs.Requests;

public class CreateCategoryRequest
{
    public required string Name { get; set; }
    public string? Description { get; set; }
}
