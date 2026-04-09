using Application.DTOs.Members;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class MemberRepository(DataContext context) : IMemberRepository
{
    public async Task<List<Member>> GetAllAsync()
    {
        return await context.Members
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        return await context.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Member> AddAsync(Member member)
    {
        await context.Members.AddAsync(member);
        await context.SaveChangesAsync();
        return member;
    }

    public async Task UpdateAsync(int id, Member member)
    {
        context.Members.Update(member);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var member = await context.Members.FindAsync(id);
        if (member != null)
        {
            context.Members.Remove(member);
            await context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsByEmailAsync(string email, int? excludeId = null)
    {
        return await context.Members.AnyAsync(m =>
            m.Email.ToLower() == email.ToLower().Trim() &&
            (excludeId == null || m.Id != excludeId));
    }

    public async Task<List<TopReaderDto>> GetTopReadersAsync(int count)
    {
        return await context.Members
            .AsNoTracking()
            .Select(m => new TopReaderDto
            {
                MemberName = m.FullName,
                TotalBorrows = m.Borrows.Count
            })
            .OrderByDescending(x => x.TotalBorrows)
            .Take(count)
            .ToListAsync();
    }
}
