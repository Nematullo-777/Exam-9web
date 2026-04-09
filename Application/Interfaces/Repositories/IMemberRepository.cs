using Application.DTOs.Members;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IMemberRepository
{
    Task<List<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<Member> AddAsync(Member member);
    Task UpdateAsync(int id, Member member);
    Task DeleteAsync(int id);
    Task<List<TopReaderDto>> GetTopReadersAsync(int count);
}
