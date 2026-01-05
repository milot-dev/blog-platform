using BlogPlatform.DTOs.Category;

namespace BlogPlatform.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryReadDto>> GetAllCategoriesAsync();
        Task<CategoryReadDto?> GetCategoryByIdAsync(Guid id);
        Task<CategoryReadDto> CreateCategoryAsync(CategoryCreateDto createDto);
        Task<CategoryReadDto?> UpdateCategoryAsync(CategoryUpdateDto updateDto);
        Task<bool> DeleteCategoryAsync(Guid id);
        Task<bool> CategoryExistsAsync(Guid id);
    }
}
