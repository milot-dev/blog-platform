using BlogPlatform.Data;
using BlogPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Repositories
{
    public class CategoryRepository : BaseRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Category?> GetByNameAsync(string name)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Name.ToLower() == name.ToLower());
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithPostCountAsync()
        {
            return await _context.Categories
                .Include(c => c.Posts)
                .Select(c => new Category
                {
                    Id = c.Id,
                    Name = c.Name,
                    Description = c.Description,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    Posts = c.Posts // This will load the posts for counting
                })
                .ToListAsync();
        }

        public async Task<bool> IsCategoryUsedAsync(Guid categoryId)
        {
            return await _context.Posts.AnyAsync(p => p.CategoryId == categoryId);
        }
    }
}
