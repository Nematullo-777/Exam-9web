using Application.DTOs.Members;
using Application.Interfaces.Services;
using Application.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/members")]
public class MembersController(IMemberService memberService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await memberService.GetAllAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await memberService.GetByIdAsync(id);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpGet("top-readers")]
    public async Task<IActionResult> GetTopReadersAsync()
    {
        var result = await memberService.GetTopReadersAsync();
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync([FromBody] CreateMemberDto dto)
    {
        var result = await memberService.AddAsync(dto);
        return result.IsSuccess ? Created("", result.Data) : HandleError(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] UpdateMemberDto dto)
    {
        var result = await memberService.UpdateAsync(id, dto);
        return result.IsSuccess ? Ok(result.Data) : HandleError(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await memberService.DeleteAsync(id);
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
