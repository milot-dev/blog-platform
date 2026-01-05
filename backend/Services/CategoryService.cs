using BlogPlatform.DTOs.Category;
using BlogPlatform.Models;
using BlogPlatform.Repositories;

namespace BlogPlatform.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryReadDto>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetCategoriesWithPostCountAsync();
            return categories.Select(MapToReadDto);
        }

        public async Task<CategoryReadDto?> GetCategoryByIdAsync(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            return category != null ? MapToReadDto(category) : null;
        }

        public async Task<CategoryReadDto> CreateCategoryAsync(CategoryCreateDto createDto)
        {
            // Check if category name already exists
            var existingCategory = await _categoryRepository.GetByNameAsync(createDto.Name);
            if (existingCategory != null)
            {
                throw new InvalidOperationException("A category with this name already exists.");
            }

            var category = new Category
            {
                Name = createDto.Name,
                Description = createDto.Description,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return MapToReadDto(category);
        }

        public async Task<CategoryReadDto?> UpdateCategoryAsync(CategoryUpdateDto updateDto)
        {
            var category = await _categoryRepository.GetByIdAsync(updateDto.Id);
            if (category == null)
            {
                return null;
            }

            // Check if another category with the same name exists
            var existingCategory = await _categoryRepository.GetByNameAsync(updateDto.Name);
            if (existingCategory != null && existingCategory.Id != updateDto.Id)
            {
                throw new InvalidOperationException("A category with this name already exists.");
            }

            category.Name = updateDto.Name;
            category.Description = updateDto.Description;
            category.UpdatedAt = DateTime.UtcNow;

            await _categoryRepository.UpdateAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return MapToReadDto(category);
        }

        public async Task<bool> DeleteCategoryAsync(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null)
            {
                return false;
            }

            // Check if category is being used by posts
            if (await _categoryRepository.IsCategoryUsedAsync(id))
            {
                throw new InvalidOperationException("Cannot delete category that is being used by posts.");
            }

            await _categoryRepository.DeleteAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> CategoryExistsAsync(Guid id)
        {
            return await _categoryRepository.ExistsAsync(id);
        }

        private CategoryReadDto MapToReadDto(Category category)
        {
            return new CategoryReadDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                CreatedAt = category.CreatedAt,
                UpdatedAt = category.UpdatedAt,
                PostsCount = category.Posts?.Count ?? 0
            };
        }
    }
}
