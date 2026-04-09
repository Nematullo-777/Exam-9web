using Application.DTOs.Categories;
using Application.Interfaces.Services;
using Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await categoryService.GetAllAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await categoryService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("with-books")]
    public async Task<IActionResult> GetWithBooksAsync()
    {
        var result = await categoryService.GetAllWithBooksAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] CreateCategoryDto dto)
    {
        var result = await categoryService.AddAsync(dto);
        return result.IsSuccess ? Created("", result.Data) : HandleError(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateCategoryDto dto)
    {
        var result = await categoryService.UpdateAsync(id, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await categoryService.DeleteAsync(id);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    private IActionResult HandleError<T>(Result<T> result)
    {
        return result.ErrorType switch
        {
            ErrorType.Validation => BadRequest(result.Error),
            ErrorType.NotFound => NotFound(result.Error),
            ErrorType.Conflict => Conflict(result.Error),
            ErrorType.Unauthorized => Unauthorized(result.Error),
            ErrorType.NoChange => Ok(result.Error),
            _ => StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
    }
}
