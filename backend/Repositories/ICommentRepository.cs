using BlogPlatform.DTOs.Reports;
using BlogPlatform.Models;

namespace BlogPlatform.Repositories
{
    public interface ICommentRepository : IBaseRepository<Comment>
    {
        Task<Comment?> GetCommentWithDetailsAsync(Guid id);
        Task<IEnumerable<Comment>> GetCommentsByPostAsync(Guid postId);
        Task<IEnumerable<Comment>> GetCommentsByAuthorAsync(Guid authorId);
        Task<IEnumerable<Comment>> GetUnapprovedCommentsAsync();
        Task<IEnumerable<CommentsByDateRangeDto>> GetCommentsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<bool> IsCommentOwnedByUserAsync(Guid commentId, Guid userId);
        Task ApproveCommentAsync(Guid commentId);
        Task RejectCommentAsync(Guid commentId);
    }
}
