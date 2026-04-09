using Application.DTOs.Borrows;
using Application.Interfaces.Repositories;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BorrowRepository(DataContext context) : IBorrowRepository
{
    public async Task<List<Borrow>> GetAllAsync()
    {
        return await context.Borrows
            .AsNoTracking()
            .Include(br => br.Book)
            .Include(br => br.Member)
            .ToListAsync();
    }

    public async Task<List<Borrow>> GetActiveAsync()
    {
        return await context.Borrows
            .AsNoTracking()
            .Include(br => br.Book)
            .Include(br => br.Member)
            .Where(br => br.ReturnDate == null)
            .ToListAsync();
    }

    public async Task<List<Borrow>> GetHistoryByMemberAsync(int memberId)
    {
        return await context.Borrows
            .AsNoTracking()
            .Include(br => br.Book)
            .Include(br => br.Member)
            .Where(br => br.MemberId == memberId)
            .OrderByDescending(br => br.BorrowDate)
            .ToListAsync();
    }

    public async Task<Borrow?> GetByIdAsync(int id)
    {
        return await context.Borrows
            .AsNoTracking()
            .Include(br => br.Book)
            .Include(br => br.Member)
            .FirstOrDefaultAsync(br => br.Id == id);
    }

    public async Task<Borrow> AddAsync(Borrow borrow)
    {
        await context.Borrows.AddAsync(borrow);
        await context.SaveChangesAsync();
        return borrow;
    }

    public async Task UpdateAsync(int id, Borrow borrow)
    {
        context.Borrows.Update(borrow);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var borrow = await context.Borrows.FindAsync(id);
        if (borrow != null)
        {
            context.Borrows.Remove(borrow);
            await context.SaveChangesAsync();
        }
    }

    public async Task<List<MonthlyBorrowDto>> GetMonthlyBorrowsAsync(int months)
    {
        var startDate = DateTime.UtcNow.AddMonths(-months + 1);
        var cutoff = new DateTime(startDate.Year, startDate.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        return await context.Borrows
            .AsNoTracking()
            .Where(br => br.BorrowDate >= cutoff)
            .GroupBy(br => new { br.BorrowDate.Year, br.BorrowDate.Month })
            .Select(g => new MonthlyBorrowDto
            {
                Month = g.Key.Year + "-" + g.Key.Month.ToString("D2"),
                Count = g.Count()
            })
            .OrderBy(x => x.Month)
            .ToListAsync();
    }

    public async Task<DashboardStatisticsDto> GetDashboardDataAsync()
    {
        var totalBooks = await context.Books.CountAsync();
        var totalMembers = await context.Members.CountAsync();
        var activeBorrows = await context.Borrows.CountAsync(br => br.ReturnDate == null);
        var totalRevenue = await context.Books
            .Join(context.Borrows,
                b => b.Id,
                br => br.BookId,
                (b, br) => b.Price)
            .SumAsync();

        return new DashboardStatisticsDto
        {
            TotalBooks = totalBooks,
            TotalMembers = totalMembers,
            ActiveBorrows = activeBorrows,
            TotalRevenue = totalRevenue
        };
    }
}
