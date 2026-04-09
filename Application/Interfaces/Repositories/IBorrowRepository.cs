using Application.DTOs.Borrows;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBorrowRepository
{
    Task<List<Borrow>> GetAllAsync();
    Task<List<Borrow>> GetActiveAsync();
    Task<List<Borrow>> GetHistoryByMemberAsync(int memberId);
    Task<Borrow?> GetByIdAsync(int id);
    Task<Borrow> AddAsync(Borrow borrow);
    Task UpdateAsync(int id, Borrow borrow);
    Task DeleteAsync(int id);
    Task<List<MonthlyBorrowDto>> GetMonthlyBorrowsAsync(int months);
    Task<DashboardStatisticsDto> GetDashboardDataAsync();
}
