using BlogPlatform.Data;
using BlogPlatform.DTOs.Post;
using BlogPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Repositories
{
    public class PostRepository : BaseRepository<Post>, IPostRepository
    {
        public PostRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Post?> GetPostWithDetailsAsync(Guid id)
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.Comments)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Post>> GetAllPostsWithDetailsAsync()
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.Comments)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetPostsByAuthorAsync(Guid authorId)
        {
            return await _context.Posts
                .Include(p => p.Category)
                .Where(p => p.AuthorId == authorId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetPostsByCategoryAsync(Guid categoryId)
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Where(p => p.CategoryId == categoryId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetPublishedPostsAsync()
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.PublishedAt ?? p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetDraftPostsAsync()
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Where(p => !p.IsPublished)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> SearchPostsAsync(PostSearchDto searchDto)
        {
            var query = _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .AsQueryable();

            // Apply filters
            if (!string.IsNullOrEmpty(searchDto.Title))
            {
                query = query.Where(p => p.Title.Contains(searchDto.Title));
            }

            if (searchDto.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == searchDto.CategoryId.Value);
            }

            if (searchDto.AuthorId.HasValue)
            {
                query = query.Where(p => p.AuthorId == searchDto.AuthorId.Value);
            }

            if (searchDto.IsPublished.HasValue)
            {
                query = query.Where(p => p.IsPublished == searchDto.IsPublished.Value);
            }

            if (searchDto.StartDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= searchDto.StartDate.Value);
            }

            if (searchDto.EndDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt <= searchDto.EndDate.Value);
            }

            // Apply sorting
            query = ApplySorting(query, searchDto.SortBy, searchDto.SortDirection);

            // Apply pagination
            return await query
                .Skip((searchDto.Page - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalPostsCountAsync(PostSearchDto searchDto)
        {
            var query = _context.Posts.AsQueryable();

            // Apply same filters as SearchPostsAsync
            if (!string.IsNullOrEmpty(searchDto.Title))
            {
                query = query.Where(p => p.Title.Contains(searchDto.Title));
            }

            if (searchDto.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == searchDto.CategoryId.Value);
            }

            if (searchDto.AuthorId.HasValue)
            {
                query = query.Where(p => p.AuthorId == searchDto.AuthorId.Value);
            }

            if (searchDto.IsPublished.HasValue)
            {
                query = query.Where(p => p.IsPublished == searchDto.IsPublished.Value);
            }

            if (searchDto.StartDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt >= searchDto.StartDate.Value);
            }

            if (searchDto.EndDate.HasValue)
            {
                query = query.Where(p => p.CreatedAt <= searchDto.EndDate.Value);
            }

            return await query.CountAsync();
        }

        public async Task<IEnumerable<Post>> GetMostCommentedPostsAsync(int count = 10)
        {
            return await _context.Posts
                .Include(p => p.Author)
                .Include(p => p.Category)
                .Include(p => p.Comments)
                .Where(p => p.IsPublished)
                .OrderByDescending(p => p.Comments.Count)
                .ThenByDescending(p => p.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<bool> IsPostOwnedByUserAsync(Guid postId, Guid userId)
        {
            return await _context.Posts.AnyAsync(p => p.Id == postId && p.AuthorId == userId);
        }

        private IQueryable<Post> ApplySorting(IQueryable<Post> query, string? sortBy, string? sortDirection)
        {
            var isDescending = sortDirection?.ToLower() == "desc";

            return sortBy?.ToLower() switch
            {
                "title" => isDescending ? query.OrderByDescending(p => p.Title) : query.OrderBy(p => p.Title),
                "createdat" => isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt),
                "updatedat" => isDescending ? query.OrderByDescending(p => p.UpdatedAt) : query.OrderBy(p => p.UpdatedAt),
                "author" => isDescending ? query.OrderByDescending(p => p.Author.FirstName).ThenByDescending(p => p.Author.LastName) : query.OrderBy(p => p.Author.FirstName).ThenBy(p => p.Author.LastName),
                "category" => isDescending ? query.OrderByDescending(p => p.Category.Name) : query.OrderBy(p => p.Category.Name),
                _ => query.OrderByDescending(p => p.CreatedAt)
            };
        }
    }
}
