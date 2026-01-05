using BlogPlatform.DTOs.Comment;

namespace BlogPlatform.Services
{
    public interface ICommentService
    {
        Task<CommentReadDto?> GetCommentByIdAsync(Guid id);
        Task<IEnumerable<CommentReadDto>> GetCommentsByPostAsync(Guid postId);
        Task<IEnumerable<CommentReadDto>> GetCommentsByCurrentUserAsync(Guid userId);
        Task<CommentReadDto> CreateCommentAsync(CommentCreateDto createDto, Guid authorId);
        Task<CommentReadDto?> UpdateCommentAsync(CommentUpdateDto updateDto, Guid userId, bool isAdmin = false);
        Task<bool> DeleteCommentAsync(Guid id, Guid userId, bool isAdmin = false);
        Task<bool> ApproveCommentAsync(Guid id);
        Task<bool> RejectCommentAsync(Guid id);
        Task<IEnumerable<CommentReadDto>> GetUnapprovedCommentsAsync();
        Task<bool> CommentExistsAsync(Guid id);
        Task<bool> IsCommentOwnedByUserAsync(Guid commentId, Guid userId);
    }
}
