using Application.Interfaces.Services;
using Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController(IBorrowService borrowService) : ControllerBase
{
    [HttpGet("monthly-borrows")]
    public async Task<IActionResult> GetMonthlyBorrowsAsync()
    {
        var result = await borrowService.GetMonthlyBorrowsAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    private IActionResult HandleError<T>(Result<T> result)
    {
        return result.ErrorType switch
        {
            ErrorType.Validation => BadRequest(result.Error),
            ErrorType.NotFound => NotFound(result.Error),
            ErrorType.Conflict => Conflict(result.Error),
            _ => StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
    }
}
