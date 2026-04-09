using Application.DTOs.Borrows;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;

namespace Application.Services;

public class BorrowService(IBorrowRepository borrowRepository) : IBorrowService
{
    public async Task<Result<List<GetBorrowDto>>> GetAllAsync()
    {
        var borrows = await borrowRepository.GetAllAsync();
        return Result<List<GetBorrowDto>>.Ok(MapToDtoList(borrows));
    }

    public async Task<Result<GetBorrowDto>> GetByIdAsync(int id)
    {
        var borrow = await borrowRepository.GetByIdAsync(id);
        if (borrow is null)
            return Result<GetBorrowDto>.Fail("Borrow record not found", ErrorType.NotFound);

        return Result<GetBorrowDto>.Ok(MapToDto(borrow));
    }

    public async Task<Result<List<GetBorrowDto>>> GetActiveAsync()
    {
        var borrows = await borrowRepository.GetActiveAsync();
        return Result<List<GetBorrowDto>>.Ok(MapToDtoList(borrows));
    }

    public async Task<Result<List<GetBorrowDto>>> GetHistoryByMemberAsync(int memberId)
    {
        var borrows = await borrowRepository.GetHistoryByMemberAsync(memberId);
        return Result<List<GetBorrowDto>>.Ok(MapToDtoList(borrows));
    }

    public async Task<Result<GetBorrowDto>> AddAsync(CreateBorrowDto dto)
    {
        var borrow = new Borrow
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            BorrowDate = DateTime.UtcNow,
            ReturnDate = null
        };

        await borrowRepository.AddAsync(borrow);

        var created = await borrowRepository.GetByIdAsync(borrow.Id);
        return Result<GetBorrowDto>.Ok(MapToDto(created!));
    }

    public async Task<Result<GetBorrowDto>> UpdateAsync(int id, UpdateBorrowDto dto)
    {
        var borrow = await borrowRepository.GetByIdAsync(id);
        if (borrow is null)
            return Result<GetBorrowDto>.Fail("Borrow record not found", ErrorType.NotFound);

        borrow.ReturnDate = dto.ReturnDate;
        await borrowRepository.UpdateAsync(id,borrow);

        var updated = await borrowRepository.GetByIdAsync(id);
        return Result<GetBorrowDto>.Ok(MapToDto(updated!));
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var borrow = await borrowRepository.GetByIdAsync(id);
        if (borrow is null)
            return Result<bool>.Fail("Borrow record not found", ErrorType.NotFound);

        await borrowRepository.DeleteAsync(id);
        return Result<bool>.Ok(true);
    }

    public async Task<Result<List<MonthlyBorrowDto>>> GetMonthlyBorrowsAsync()
    {
        var data = await borrowRepository.GetMonthlyBorrowsAsync(6);
        var dto = data.Select(d => new MonthlyBorrowDto
        {
            Month = d.Month,
            Count = d.Count
        }).ToList();
        return Result<List<MonthlyBorrowDto>>.Ok(dto);
    }

    public async Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync()
    {
        var data = await borrowRepository.GetDashboardDataAsync();
        return Result<DashboardStatisticsDto>.Ok(new DashboardStatisticsDto
        {
            TotalBooks = data.TotalBooks,
            TotalMembers = data.TotalMembers,
            ActiveBorrows = data.ActiveBorrows,
            TotalRevenue = data.TotalRevenue
        });
    }


    private static List<GetBorrowDto> MapToDtoList(List<Borrow> borrows)
    {
        return borrows.Select(MapToDto).ToList();
    }


    private static GetBorrowDto MapToDto(Borrow borrow) => new GetBorrowDto
    {
        Id = borrow.Id,
        BookId = borrow.BookId,
        BookTitle = borrow.Book?.Title ?? string.Empty,
        MemberId = borrow.MemberId,
        MemberName = borrow.Member?.FullName ?? string.Empty,
        BorrowDate = borrow.BorrowDate,
        ReturnDate = borrow.ReturnDate
    };

}
