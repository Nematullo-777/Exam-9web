using Application.DTOs.Books;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Pagination;
using Application.Results;

namespace Application.Services;

public class BookService(IBookRepository bookRepository) : IBookService
{
    public async Task<Result<List<GetBookDto>>> GetAllAsync()
    {
        var books = await bookRepository.GetAllAsync();

        var dto = books.Select(book => new GetBookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            CategoryId = book.CategoryId,
            CategoryName = book.Category.Name
        }).ToList();

        return Result<List<GetBookDto>>.Ok(dto);
    }

    public async Task<Result<PagedResult<GetBookDto>>> GetFilteredAsync(BookFilterParams filter)
    {
        var paged = await bookRepository.GetFilteredAsync(filter);

        var dto = paged.Items.Select(book => new GetBookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            CategoryId = book.CategoryId,
            CategoryName = book.Category.Name
        }).ToList();

        return Result<PagedResult<GetBookDto>>.Ok(PagedResult<GetBookDto>.Ok(dto, paged.TotalCount, paged.Page, paged.PageSize));
    }

    public async Task<Result<GetBookDto>> GetByIdAsync(int id)
    {
        var book = await bookRepository.GetByIdAsync(id);
        if (book is null)
            return Result<GetBookDto>.Fail("Book not found", ErrorType.NotFound);

        return Result<GetBookDto>.Ok(new GetBookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            CategoryId = book.CategoryId,
            CategoryName = book.Category.Name
        });
    }

    public async Task<Result<BookDetailsDto>> GetDetailsAsync(int id)
    {
        var book = await bookRepository.GetWithDetailsAsync(id);
        if (book is null)
            return Result<BookDetailsDto>.Fail("Book not found", ErrorType.NotFound);

        return Result<BookDetailsDto>.Ok(new BookDetailsDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            Category = book.Category.Name,
            Borrows = book.Borrows.Select(b => new BorrowInfoDto
            {
                BorrowId = b.Id,
                MemberName = b.Member.FullName,
                BorrowDate = b.BorrowDate,
                ReturnDate = b.ReturnDate
            }).ToList()
        });
    }

    public async Task<Result<GetBookDto>> AddAsync(CreateBookDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Title))
            return Result<GetBookDto>.Fail("Title is required", ErrorType.Validation);

        if (string.IsNullOrWhiteSpace(dto.Author))
            return Result<GetBookDto>.Fail("Author is required", ErrorType.Validation);

        if (dto.Price <= 0)
            return Result<GetBookDto>.Fail("Price must be greater than 0", ErrorType.Validation);

        var book = new Domain.Entities.Book
        {
            Title = dto.Title.Trim(),
            Author = dto.Author.Trim(),
            Price = dto.Price,
            PublishedYear = dto.PublishedYear,
            CategoryId = dto.CategoryId
        };

        await bookRepository.AddAsync(book);

        var created = await bookRepository.GetByIdAsync(book.Id);

        return Result<GetBookDto>.Ok(new GetBookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            CategoryId = book.CategoryId,
            CategoryName = created?.Category.Name ?? string.Empty
        });
    }

    public async Task<Result<GetBookDto>> UpdateAsync(int id, UpdateBookDto dto)
    {
        var book = await bookRepository.GetByIdAsync(id);
        if (book is null)
            return Result<GetBookDto>.Fail("Book not found", ErrorType.NotFound);

        book.Title = dto.Title.Trim();
        book.Author = dto.Author.Trim();
        book.Price = dto.Price;
        book.PublishedYear = dto.PublishedYear;
        book.CategoryId = dto.CategoryId;

        await bookRepository.UpdateAsync(id,book);

        var updated = await bookRepository.GetByIdAsync(book.Id);

        return Result<GetBookDto>.Ok(new GetBookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Price = book.Price,
            PublishedYear = book.PublishedYear,
            CategoryId = book.CategoryId,
            CategoryName = updated?.Category.Name ?? string.Empty
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var book = await bookRepository.GetByIdAsync(id);
        if (book is null)
            return Result<bool>.Fail("Book not found", ErrorType.NotFound);

        await bookRepository.DeleteAsync(id);
        return Result<bool>.Ok(true);
    }

    public async Task<Result<BookStatisticsDto>> GetStatisticsAsync()
    {
        var stats = await bookRepository.GetStatisticsAsync();
        return Result<BookStatisticsDto>.Ok(new BookStatisticsDto
        {
            TotalBooks = stats.TotalBooks,
            AveragePrice = stats.AveragePrice,
            TotalBorrows = stats.TotalBorrows
        });
    }

    public async Task<Result<List<TopBorrowedBookDto>>> GetTopBorrowedAsync()
    {
        var top = await bookRepository.GetTopBorrowedAsync(5);
        var dto = top.Select(t => new TopBorrowedBookDto
        {
            BookTitle = t.BookTitle,
            TotalBorrows = t.TotalBorrows
        }).ToList();
        return Result<List<TopBorrowedBookDto>>.Ok(dto);
    }
}
