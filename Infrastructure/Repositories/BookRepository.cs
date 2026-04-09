using System.Linq;
using Application.DTOs.Books;
using Application.Interfaces.Repositories;
using Application.Pagination;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class BookRepository(DataContext context) : IBookRepository
{
    public async Task<List<Book>> GetAllAsync()
    {
        return await context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .ToListAsync();
    }

    public async Task<PagedResult<Book>> GetFilteredAsync(BookFilterParams filter)
    {
        var query = context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.ToLower();
            query = query.Where(b =>
                b.Title.ToLower().Contains(term) ||
                b.Author.ToLower().Contains(term));
        }

        if (filter.CategoryId.HasValue)
            query = query.Where(b => b.CategoryId == filter.CategoryId.Value);

        if (filter.MinPrice.HasValue)
            query = query.Where(b => b.Price >= filter.MinPrice.Value);

        if (filter.MaxPrice.HasValue)
            query = query.Where(b => b.Price <= filter.MaxPrice.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .Skip((int)((filter.PageNumber - 1) * filter.PageSize))
            .Take((int)filter.PageSize)
            .ToListAsync();

        return PagedResult<Book>.Ok(items, totalCount, filter.PageNumber, (int)filter.PageSize); 
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book?> GetWithDetailsAsync(int id)
    {
        return await context.Books
            .AsNoTracking()
            .Include(b => b.Category)
            .Include(b => b.Borrows)
                .ThenInclude(br => br.Member)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Book> AddAsync(Book book)
    {
        await context.Books.AddAsync(book);
        await context.SaveChangesAsync();
        return book;
    }

    public async Task UpdateAsync(int id,Book book)
    {
        var existingBook = await context.Books.FindAsync(id);
        if (existingBook == null)
            throw new KeyNotFoundException("Book not found");
        context.Books.Update(book);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var book = await context.Books.FindAsync(id);
        if (book != null)
        {
            context.Books.Remove(book);
            await context.SaveChangesAsync();
        }
    }

    public async Task<BookStatisticsDto> GetStatisticsAsync()
    {
        var totalBooks = await context.Books.CountAsync();
        var averagePrice = totalBooks > 0
            ? await context.Books.AverageAsync(b => b.Price)
            : 0m;
        var totalBorrows = await context.Borrows.CountAsync();

        return new BookStatisticsDto
        {
            TotalBooks = totalBooks,
            AveragePrice = Math.Round(averagePrice, 2),
            TotalBorrows = totalBorrows
        };
    }

    public async Task<List<TopBorrowedBookDto>> GetTopBorrowedAsync(int count)
    {
        return await context.Borrows
            .AsNoTracking()
            .GroupBy(br => br.Book.Title)
            .Select(g => new TopBorrowedBookDto
            {
                BookTitle = g.Key,
                TotalBorrows = g.Count()
            })
            .OrderByDescending(x => x.TotalBorrows)
            .Take(count)
            .ToListAsync();
    }
}
