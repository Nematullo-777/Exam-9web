using Application.DTOs.Members;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;

namespace Application.Services;

public class MemberService(IMemberRepository memberRepository) : IMemberService
{
    public async Task<Result<List<GetMemberDto>>> GetAllAsync()
    {
        var members = await memberRepository.GetAllAsync();
        var dto = members.Select(m => new GetMemberDto
        {
            Id = m.Id,
            FullName = m.FullName,
            Email = m.Email,
            RegisteredAt = m.RegisteredAt
        }).ToList();
        return Result<List<GetMemberDto>>.Ok(dto);
    }

    public async Task<Result<GetMemberDto>> GetByIdAsync(int id)
    {
        var member = await memberRepository.GetByIdAsync(id);
        if (member is null)
            return Result<GetMemberDto>.Fail("Member not found", ErrorType.NotFound);

        return Result<GetMemberDto>.Ok(new GetMemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            RegisteredAt = member.RegisteredAt
        });
    }

    public async Task<Result<GetMemberDto>> AddAsync(CreateMemberDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return Result<GetMemberDto>.Fail("FullName is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(dto.Email))
            return Result<GetMemberDto>.Fail("Email is required", ErrorType.Validation);

        var member = new Domain.Entities.Member
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim().ToLower(),
            RegisteredAt = DateTime.UtcNow
        };

        await memberRepository.AddAsync(member);

        return Result<GetMemberDto>.Ok(new GetMemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            RegisteredAt = member.RegisteredAt
        });
    }

    public async Task<Result<GetMemberDto>> UpdateAsync(int id, UpdateMemberDto dto)
    {
        var member = await memberRepository.GetByIdAsync(id);
        if (member is null)
            return Result<GetMemberDto>.Fail("Member not found", ErrorType.NotFound);


        member.FullName = dto.FullName.Trim();
        member.Email = dto.Email.Trim().ToLower();

        await memberRepository.UpdateAsync(id, member);

        return Result<GetMemberDto>.Ok(new GetMemberDto
        {
            Id = member.Id,
            FullName = member.FullName,
            Email = member.Email,
            RegisteredAt = member.RegisteredAt
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var member = await memberRepository.GetByIdAsync(id);
        if (member is null)
            return Result<bool>.Fail("Member not found", ErrorType.NotFound);

        await memberRepository.DeleteAsync(id);
        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<TopReaderDto>>> GetTopReadersAsync()
    {
        var top = await memberRepository.GetTopReadersAsync(3);
        var dto = top.Select(t => new TopReaderDto
        {
            MemberName = t.MemberName,
            TotalBorrows = t.TotalBorrows
        }).ToList();
        return Result<List<TopReaderDto>>.Ok(dto);
    }
}
