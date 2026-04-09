using Application.DTOs.Categories;
using Application.Results;

namespace Application.Interfaces.Services;

public interface ICategoryService
{
    Task<Result<List<GetCategoryDto>>> GetAllAsync();
    Task<Result<GetCategoryDto>> GetByIdAsync(int id);
    Task<Result<List<CategoryWithBooksDto>>> GetAllWithBooksAsync();
    Task<Result<GetCategoryDto>> AddAsync(CreateCategoryDto dto);
    Task<Result<GetCategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}
