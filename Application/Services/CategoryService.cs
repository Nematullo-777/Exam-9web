using Application.DTOs.Books;
using Application.DTOs.Categories;
using Application.Interfaces.Repositories;
using Application.Interfaces.Services;
using Application.Results;

namespace Application.Services;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    public async Task<Result<List<GetCategoryDto>>> GetAllAsync()
    {
        var categories = await categoryRepository.GetAllAsync();
        var dto = categories.Select(c => new GetCategoryDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description
        }).ToList();
        return Result<List<GetCategoryDto>>.Ok(dto);
    }

    public async Task<Result<GetCategoryDto>> GetByIdAsync(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null)
            return Result<GetCategoryDto>.Fail("Category not found", ErrorType.NotFound);

        return Result<GetCategoryDto>.Ok(new GetCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        });
    }

    public async Task<Result<List<CategoryWithBooksDto>>> GetAllWithBooksAsync()
    {
        var categories = await categoryRepository.GetAllWithBooksAsync();
        var dto = categories.Select(c => new CategoryWithBooksDto
        {
            CategoryId = c.Id,
            CategoryName = c.Name,
            Books = c.Books.Select(b => new GetBookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price,
                PublishedYear = b.PublishedYear,
                CategoryId = b.CategoryId,
                CategoryName = c.Name
            }).ToList()
        }).ToList();
        return Result<List<CategoryWithBooksDto>>.Ok(dto);
    }

    public async Task<Result<GetCategoryDto>> AddAsync(CreateCategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return Result<GetCategoryDto>.Fail("Name is required", ErrorType.Validation);


        var category = new Domain.Entities.Category
        {
            Name = dto.Name.Trim(),
            Description = dto.Description
        };

        await categoryRepository.AddAsync(category);

        return Result<GetCategoryDto>.Ok(new GetCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        });
    }

    public async Task<Result<GetCategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null)
            return Result<GetCategoryDto>.Fail("Category not found", ErrorType.NotFound);

        category.Name = dto.Name.Trim();
        category.Description = dto.Description;

        await categoryRepository.UpdateAsync(id,category);

        return Result<GetCategoryDto>.Ok(new GetCategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description
        });
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var category = await categoryRepository.GetByIdAsync(id);
        if (category is null)
            return Result<bool>.Fail("Category not found", ErrorType.NotFound);

        await categoryRepository.DeleteAsync(id);
        return Result<bool>.Ok(true);
    }
}
