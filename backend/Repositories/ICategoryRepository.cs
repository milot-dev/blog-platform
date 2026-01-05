using BlogPlatform.Models;

namespace BlogPlatform.Repositories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<Category?> GetByNameAsync(string name);
        Task<IEnumerable<Category>> GetCategoriesWithPostCountAsync();
        Task<bool> IsCategoryUsedAsync(Guid categoryId);
    }
}
