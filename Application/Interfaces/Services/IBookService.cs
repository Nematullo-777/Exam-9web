using Application.DTOs.Books;
using Application.Pagination;
using Application.Results;

namespace Application.Interfaces.Services;

public interface IBookService
{
    Task<Result<List<GetBookDto>>> GetAllAsync();
    Task<Result<PagedResult<GetBookDto>>> GetFilteredAsync(BookFilterParams filter);
    Task<Result<GetBookDto>> GetByIdAsync(int id);
    Task<Result<BookDetailsDto>> GetDetailsAsync(int id);
    Task<Result<GetBookDto>> AddAsync(CreateBookDto dto);
    Task<Result<GetBookDto>> UpdateAsync(int id, UpdateBookDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<BookStatisticsDto>> GetStatisticsAsync();
    Task<Result<List<TopBorrowedBookDto>>> GetTopBorrowedAsync();
}
