using BlogPlatform.DTOs.Post;

namespace BlogPlatform.Services
{
    public interface IPostService
    {
        Task<PostReadDto?> GetPostByIdAsync(Guid id);
        Task<PostSummaryDto?> GetPostSummaryByIdAsync(Guid id);
        Task<IEnumerable<PostSummaryDto>> GetAllPostsAsync();
        Task<IEnumerable<PostSummaryDto>> GetPublishedPostsAsync();
        Task<IEnumerable<PostSummaryDto>> GetPostsByAuthorAsync(Guid authorId);
        Task<IEnumerable<PostSummaryDto>> GetPostsByCategoryAsync(Guid categoryId);
        Task<IEnumerable<PostSummaryDto>> GetPostsByCurrentUserAsync(Guid userId);
        Task<PostReadDto> CreatePostAsync(PostCreateDto createDto, Guid authorId);
        Task<PostReadDto?> UpdatePostAsync(PostUpdateDto updateDto, Guid userId, bool isAdmin = false);
        Task<bool> DeletePostAsync(Guid id, Guid userId, bool isAdmin = false);
        Task<bool> PublishPostAsync(Guid id, Guid userId, bool isAdmin = false);
        Task<bool> UnpublishPostAsync(Guid id, Guid userId, bool isAdmin = false);
        Task<(IEnumerable<PostSummaryDto> Posts, int TotalCount)> SearchPostsAsync(PostSearchDto searchDto);
        Task<bool> PostExistsAsync(Guid id);
        Task<bool> IsPostOwnedByUserAsync(Guid postId, Guid userId);
    }
}
