using BlogPlatform.Data;
using BlogPlatform.DTOs.Reports;
using BlogPlatform.Models;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Repositories
{
    public class CommentRepository : BaseRepository<Comment>, ICommentRepository
    {
        public CommentRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<Comment?> GetCommentWithDetailsAsync(Guid id)
        {
            return await _context.Comments
                .Include(c => c.Post)
                .Include(c => c.Author)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Comment>> GetCommentsByPostAsync(Guid postId)
        {
            return await _context.Comments
                .Include(c => c.Author)
                .Where(c => c.PostId == postId && c.IsApproved)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Comment>> GetCommentsByAuthorAsync(Guid authorId)
        {
            return await _context.Comments
                .Include(c => c.Post)
                .Where(c => c.AuthorId == authorId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Comment>> GetUnapprovedCommentsAsync()
        {
            return await _context.Comments
                .Include(c => c.Author)
                .Include(c => c.Post)
                .Where(c => !c.IsApproved)
                .OrderBy(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<CommentsByDateRangeDto>> GetCommentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            // Ensure dates are in UTC for PostgreSQL compatibility
            var startUtc = startDate.ToUniversalTime().Date;
            var endUtc = endDate.ToUniversalTime().Date;

            return await _context.Comments
                .Where(c => c.CreatedAt.Date >= startUtc && c.CreatedAt.Date <= endUtc)
                .GroupBy(c => c.CreatedAt.Date)
                .Select(g => new CommentsByDateRangeDto
                {
                    Date = g.Key,
                    CommentsCount = g.Count(),
                    ApprovedComments = g.Count(c => c.IsApproved),
                    UnapprovedComments = g.Count(c => !c.IsApproved)
                })
                .OrderBy(dto => dto.Date)
                .ToListAsync();
        }

        public async Task<bool> IsCommentOwnedByUserAsync(Guid commentId, Guid userId)
        {
            return await _context.Comments.AnyAsync(c => c.Id == commentId && c.AuthorId == userId);
        }

        public async Task ApproveCommentAsync(Guid commentId)
        {
            var comment = await GetByIdAsync(commentId);
            if (comment != null)
            {
                comment.IsApproved = true;
                comment.UpdatedAt = DateTime.UtcNow;
                await UpdateAsync(comment);
            }
        }

        public async Task RejectCommentAsync(Guid commentId)
        {
            var comment = await GetByIdAsync(commentId);
            if (comment != null)
            {
                comment.IsApproved = false;
                comment.UpdatedAt = DateTime.UtcNow;
                await UpdateAsync(comment);
            }
        }
    }
}
