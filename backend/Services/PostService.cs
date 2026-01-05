using BlogPlatform.DTOs.Post;
using BlogPlatform.Models;
using BlogPlatform.Repositories;

namespace BlogPlatform.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserRepository _userRepository;

        public PostService(IPostRepository postRepository, ICategoryRepository categoryRepository, IUserRepository userRepository)
        {
            _postRepository = postRepository;
            _categoryRepository = categoryRepository;
            _userRepository = userRepository;
        }

        public async Task<PostReadDto?> GetPostByIdAsync(Guid id)
        {
            var post = await _postRepository.GetPostWithDetailsAsync(id);
            return post != null ? MapToReadDto(post) : null;
        }

        public async Task<PostSummaryDto?> GetPostSummaryByIdAsync(Guid id)
        {
            var post = await _postRepository.GetPostWithDetailsAsync(id);
            return post != null ? MapToSummaryDto(post) : null;
        }

        public async Task<IEnumerable<PostSummaryDto>> GetAllPostsAsync()
        {
            var posts = await _postRepository.GetAllPostsWithDetailsAsync();
            return posts.Select(MapToSummaryDto);
        }

        public async Task<IEnumerable<PostSummaryDto>> GetPublishedPostsAsync()
        {
            var posts = await _postRepository.GetPublishedPostsAsync();
            return posts.Select(MapToSummaryDto);
        }

        public async Task<IEnumerable<PostSummaryDto>> GetPostsByAuthorAsync(Guid authorId)
        {
            var posts = await _postRepository.GetPostsByAuthorAsync(authorId);
            return posts.Select(MapToSummaryDto);
        }

        public async Task<IEnumerable<PostSummaryDto>> GetPostsByCategoryAsync(Guid categoryId)
        {
            var posts = await _postRepository.GetPostsByCategoryAsync(categoryId);
            return posts.Select(MapToSummaryDto);
        }

        public async Task<IEnumerable<PostSummaryDto>> GetPostsByCurrentUserAsync(Guid userId)
        {
            var posts = await _postRepository.GetPostsByAuthorAsync(userId);
            return posts.Select(MapToSummaryDto);
        }

        public async Task<PostReadDto> CreatePostAsync(PostCreateDto createDto, Guid authorId)
        {
            // Validate category exists
            var category = await _categoryRepository.GetByIdAsync(createDto.CategoryId);
            if (category == null)
            {
                throw new InvalidOperationException("Invalid category selected.");
            }

            var post = new Post
            {
                Title = createDto.Title,
                Content = createDto.Content,
                Excerpt = createDto.Excerpt,
                IsPublished = createDto.IsPublished,
                PublishedAt = createDto.IsPublished ? DateTime.UtcNow : null,
                AuthorId = authorId,
                CategoryId = createDto.CategoryId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _postRepository.AddAsync(post);
            await _postRepository.SaveChangesAsync();

            // Reload with details
            var createdPost = await _postRepository.GetPostWithDetailsAsync(post.Id);
            return MapToReadDto(createdPost!);
        }

        public async Task<PostReadDto?> UpdatePostAsync(PostUpdateDto updateDto, Guid userId, bool isAdmin = false)
        {
            var post = await _postRepository.GetPostWithDetailsAsync(updateDto.Id);
            if (post == null)
            {
                return null;
            }

            // Check ownership unless user is admin
            if (!isAdmin && post.AuthorId != userId)
            {
                throw new UnauthorizedAccessException("You can only edit your own posts.");
            }

            // Validate category exists
            var category = await _categoryRepository.GetByIdAsync(updateDto.CategoryId);
            if (category == null)
            {
                throw new InvalidOperationException("Invalid category selected.");
            }

            post.Title = updateDto.Title;
            post.Content = updateDto.Content;
            post.Excerpt = updateDto.Excerpt;
            post.IsPublished = updateDto.IsPublished;
            post.PublishedAt = updateDto.IsPublished && !post.IsPublished ? DateTime.UtcNow : post.PublishedAt;
            post.CategoryId = updateDto.CategoryId;
            post.UpdatedAt = DateTime.UtcNow;

            await _postRepository.UpdateAsync(post);
            await _postRepository.SaveChangesAsync();

            return MapToReadDto(post);
        }

        public async Task<bool> DeletePostAsync(Guid id, Guid userId, bool isAdmin = false)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
            {
                return false;
            }

            // Check ownership unless user is admin
            if (!isAdmin && post.AuthorId != userId)
            {
                throw new UnauthorizedAccessException("You can only delete your own posts.");
            }

            await _postRepository.DeleteAsync(post);
            await _postRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> PublishPostAsync(Guid id, Guid userId, bool isAdmin = false)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
            {
                return false;
            }

            // Check ownership unless user is admin
            if (!isAdmin && post.AuthorId != userId)
            {
                throw new UnauthorizedAccessException("You can only publish your own posts.");
            }

            post.IsPublished = true;
            post.PublishedAt = DateTime.UtcNow;
            post.UpdatedAt = DateTime.UtcNow;

            await _postRepository.UpdateAsync(post);
            await _postRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UnpublishPostAsync(Guid id, Guid userId, bool isAdmin = false)
        {
            var post = await _postRepository.GetByIdAsync(id);
            if (post == null)
            {
                return false;
            }

            // Check ownership unless user is admin
            if (!isAdmin && post.AuthorId != userId)
            {
                throw new UnauthorizedAccessException("You can only unpublish your own posts.");
            }

            post.IsPublished = false;
            post.PublishedAt = null;
            post.UpdatedAt = DateTime.UtcNow;

            await _postRepository.UpdateAsync(post);
            await _postRepository.SaveChangesAsync();

            return true;
        }

        public async Task<(IEnumerable<PostSummaryDto> Posts, int TotalCount)> SearchPostsAsync(PostSearchDto searchDto)
        {
            var posts = await _postRepository.SearchPostsAsync(searchDto);
            var totalCount = await _postRepository.GetTotalPostsCountAsync(searchDto);

            return (posts.Select(MapToSummaryDto), totalCount);
        }

        public async Task<bool> PostExistsAsync(Guid id)
        {
            return await _postRepository.ExistsAsync(id);
        }

        public async Task<bool> IsPostOwnedByUserAsync(Guid postId, Guid userId)
        {
            return await _postRepository.IsPostOwnedByUserAsync(postId, userId);
        }

        private PostReadDto MapToReadDto(Post post)
        {
            return new PostReadDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                Excerpt = post.Excerpt,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt,
                IsPublished = post.IsPublished,
                PublishedAt = post.PublishedAt,
                AuthorId = post.AuthorId,
                AuthorName = post.Author?.FullName ?? "Unknown",
                AuthorEmail = post.Author?.Email ?? "Unknown",
                CategoryId = post.CategoryId,
                CategoryName = post.Category?.Name ?? "Uncategorized",
                CommentsCount = post.Comments?.Count ?? 0
            };
        }

        private PostSummaryDto MapToSummaryDto(Post post)
        {
            return new PostSummaryDto
            {
                Id = post.Id,
                Title = post.Title,
                Excerpt = post.Excerpt,
                CreatedAt = post.CreatedAt,
                UpdatedAt = post.UpdatedAt,
                IsPublished = post.IsPublished,
                PublishedAt = post.PublishedAt,
                AuthorId = post.AuthorId,
                AuthorName = post.Author?.FullName ?? "Unknown",
                CategoryId = post.CategoryId,
                CategoryName = post.Category?.Name ?? "Uncategorized",
                CommentsCount = post.Comments?.Count ?? 0
            };
        }
    }
}
