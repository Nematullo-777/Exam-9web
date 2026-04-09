using Application.DTOs.Borrows;
using Application.Results;

namespace Application.Interfaces.Services;

public interface IBorrowService
{
    Task<Result<List<GetBorrowDto>>> GetAllAsync();
    Task<Result<GetBorrowDto>> GetByIdAsync(int id);
    Task<Result<List<GetBorrowDto>>> GetActiveAsync();
    Task<Result<List<GetBorrowDto>>> GetHistoryByMemberAsync(int memberId);
    Task<Result<GetBorrowDto>> AddAsync(CreateBorrowDto dto);
    Task<Result<GetBorrowDto>> UpdateAsync(int id, UpdateBorrowDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<List<MonthlyBorrowDto>>> GetMonthlyBorrowsAsync();
    Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync();
}
