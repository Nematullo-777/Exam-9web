using Application.Interfaces.Services;
using Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController(IBorrowService borrowService) : ControllerBase
{
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatisticsAsync()
    {
        var result = await borrowService.GetDashboardStatisticsAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    private IActionResult HandleError<T>(Result<T> result)
    {
        return result.ErrorType switch
        {
            ErrorType.Validation => BadRequest(result.Error),
            ErrorType.NotFound => NotFound(result.Error),
            _ => StatusCode(StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };
    }
}
