using BlogPlatform.DTOs.Post;
using BlogPlatform.Models;

namespace BlogPlatform.Repositories
{
    public interface IPostRepository : IBaseRepository<Post>
    {
        Task<Post?> GetPostWithDetailsAsync(Guid id);
        Task<IEnumerable<Post>> GetPostsByAuthorAsync(Guid authorId);
        Task<IEnumerable<Post>> GetPostsByCategoryAsync(Guid categoryId);
        Task<IEnumerable<Post>> GetPublishedPostsAsync();
        Task<IEnumerable<Post>> GetDraftPostsAsync();
        Task<IEnumerable<Post>> GetAllPostsWithDetailsAsync();
        Task<IEnumerable<Post>> SearchPostsAsync(PostSearchDto searchDto);
        Task<int> GetTotalPostsCountAsync(PostSearchDto searchDto);
        Task<IEnumerable<Post>> GetMostCommentedPostsAsync(int count = 10);
        Task<bool> IsPostOwnedByUserAsync(Guid postId, Guid userId);
    }
}
