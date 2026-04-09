using Application.DTOs.Books;
using Application.Interfaces.Services;
using Application.Pagination;
using Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/books")]
public class BooksController(IBookService bookService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await bookService.GetAllAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("filter")]
    public async Task<IActionResult> GetFilteredAsync([FromQuery] BookFilterParams filter)
    {
        var result = await bookService.GetFilteredAsync(filter);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await bookService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("details/{id}")]
    public async Task<IActionResult> GetDetailsAsync(int id)
    {
        var result = await bookService.GetDetailsAsync(id);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatisticsAsync()
    {
        var result = await bookService.GetStatisticsAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("top-borrowed")]
    public async Task<IActionResult> GetTopBorrowedAsync()
    {
        var result = await bookService.GetTopBorrowedAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] CreateBookDto dto)
    {
        var result = await bookService.AddAsync(dto);
        return result.IsSuccess ? Created("", result.Data) : HandleError(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateBookDto dto)
    {
        var result = await bookService.UpdateAsync(id, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await bookService.DeleteAsync(id);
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
