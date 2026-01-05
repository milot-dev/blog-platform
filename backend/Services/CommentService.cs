using BlogPlatform.DTOs.Comment;
using BlogPlatform.Models;
using BlogPlatform.Repositories;

namespace BlogPlatform.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IPostRepository _postRepository;

        public CommentService(ICommentRepository commentRepository, IPostRepository postRepository)
        {
            _commentRepository = commentRepository;
            _postRepository = postRepository;
        }

        public async Task<CommentReadDto?> GetCommentByIdAsync(Guid id)
        {
            var comment = await _commentRepository.GetCommentWithDetailsAsync(id);
            return comment != null ? MapToReadDto(comment) : null;
        }

        public async Task<IEnumerable<CommentReadDto>> GetCommentsByPostAsync(Guid postId)
        {
            // Validate post exists
            if (!await _postRepository.ExistsAsync(postId))
            {
                throw new InvalidOperationException("Post not found.");
            }

            var comments = await _commentRepository.GetCommentsByPostAsync(postId);
            return comments.Select(MapToReadDto);
        }

        public async Task<IEnumerable<CommentReadDto>> GetCommentsByCurrentUserAsync(Guid userId)
        {
            var comments = await _commentRepository.GetCommentsByAuthorAsync(userId);
            return comments.Select(MapToReadDto);
        }

        public async Task<CommentReadDto> CreateCommentAsync(CommentCreateDto createDto, Guid authorId)
        {
            // Validate post exists
            if (!await _postRepository.ExistsAsync(createDto.PostId))
            {
                throw new InvalidOperationException("Post not found.");
            }

            var comment = new Comment
            {
                Content = createDto.Content,
                PostId = createDto.PostId,
                AuthorId = authorId,
                IsApproved = true, // Auto-approve for simplicity
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _commentRepository.AddAsync(comment);
            await _commentRepository.SaveChangesAsync();

            // Reload with details
            var createdComment = await _commentRepository.GetCommentWithDetailsAsync(comment.Id);
            return MapToReadDto(createdComment!);
        }

        public async Task<CommentReadDto?> UpdateCommentAsync(CommentUpdateDto updateDto, Guid userId, bool isAdmin = false)
        {
            var comment = await _commentRepository.GetCommentWithDetailsAsync(updateDto.Id);
            if (comment == null)
            {
                return null;
            }

            // Check ownership unless user is admin
            if (!isAdmin && comment.AuthorId != userId)
            {
                throw new UnauthorizedAccessException("You can only edit your own comments.");
            }

            comment.Content = updateDto.Content;
            comment.UpdatedAt = DateTime.UtcNow;

            await _commentRepository.UpdateAsync(comment);
            await _commentRepository.SaveChangesAsync();

            return MapToReadDto(comment);
        }

        public async Task<bool> DeleteCommentAsync(Guid id, Guid userId, bool isAdmin = false)
        {
            var comment = await _commentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                return false;
            }

            // Check ownership unless user is admin
            if (!isAdmin && comment.AuthorId != userId)
            {
                throw new UnauthorizedAccessException("You can only delete your own comments.");
            }

            await _commentRepository.DeleteAsync(comment);
            await _commentRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ApproveCommentAsync(Guid id)
        {
            var comment = await _commentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                return false;
            }

            await _commentRepository.ApproveCommentAsync(id);
            await _commentRepository.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RejectCommentAsync(Guid id)
        {
            var comment = await _commentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                return false;
            }

            await _commentRepository.RejectCommentAsync(id);
            await _commentRepository.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<CommentReadDto>> GetUnapprovedCommentsAsync()
        {
            var comments = await _commentRepository.GetUnapprovedCommentsAsync();
            return comments.Select(MapToReadDto);
        }

        public async Task<bool> CommentExistsAsync(Guid id)
        {
            return await _commentRepository.ExistsAsync(id);
        }

        public async Task<bool> IsCommentOwnedByUserAsync(Guid commentId, Guid userId)
        {
            return await _commentRepository.IsCommentOwnedByUserAsync(commentId, userId);
        }

        private CommentReadDto MapToReadDto(Comment comment)
        {
            return new CommentReadDto
            {
                Id = comment.Id,
                Content = comment.Content,
                CreatedAt = comment.CreatedAt,
                UpdatedAt = comment.UpdatedAt,
                IsApproved = comment.IsApproved,
                PostId = comment.PostId,
                PostTitle = comment.Post?.Title ?? "Unknown Post",
                AuthorId = comment.AuthorId,
                AuthorName = comment.Author?.FullName ?? "Unknown",
                AuthorEmail = comment.Author?.Email ?? "Unknown"
            };
        }
    }
}
