using Application.DTOs.Books;
using Application.Pagination;
using Domain.Entities;

namespace Application.Interfaces.Repositories;

public interface IBookRepository
{
    Task<List<Book>> GetAllAsync();
    Task<PagedResult<Book>> GetFilteredAsync(BookFilterParams filter);
    Task<Book?> GetByIdAsync(int id);
    Task<Book?> GetWithDetailsAsync(int id);
    Task<Book> AddAsync(Book book);
    Task UpdateAsync(int id, Book book);
    Task DeleteAsync(int id);
    Task<BookStatisticsDto> GetStatisticsAsync();
    Task<List<TopBorrowedBookDto>> GetTopBorrowedAsync(int count);
}

