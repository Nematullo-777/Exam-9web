using Application.DTOs.Members;
using Application.Results;

namespace Application.Interfaces.Services;

public interface IMemberService
{
    Task<Result<List<GetMemberDto>>> GetAllAsync();
    Task<Result<GetMemberDto>> GetByIdAsync(int id);
    Task<Result<GetMemberDto>> AddAsync(CreateMemberDto dto);
    Task<Result<GetMemberDto>> UpdateAsync(int id, UpdateMemberDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<List<TopReaderDto>>> GetTopReadersAsync();
}
