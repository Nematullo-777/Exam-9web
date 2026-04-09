using Application.DTOs.Borrows;
using Application.Interfaces.Services;
using Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/borrows")]
public class BorrowsController(IBorrowService borrowService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await borrowService.GetAllAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await borrowService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActiveAsync()
    {
        var result = await borrowService.GetActiveAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("history")]
    public async Task<IActionResult> GetHistoryAsync([FromQuery] int memberId)
    {
        var result = await borrowService.GetHistoryByMemberAsync(memberId);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] CreateBorrowDto dto)
    {
        var result = await borrowService.AddAsync(dto);
        return result.IsSuccess ? Created("", result.Data) : HandleError(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateBorrowDto dto)
    {
        var result = await borrowService.UpdateAsync(id, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await borrowService.DeleteAsync(id);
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
