using BlogPlatform.DTOs.Reports;

namespace BlogPlatform.Services
{
    public interface IReportService
    {
        Task<IEnumerable<PostsPerCategoryDto>> GetPostsPerCategoryAsync();
        Task<IEnumerable<PostsPerUserDto>> GetPostsPerUserAsync();
        Task<IEnumerable<MostCommentedPostsDto>> GetMostCommentedPostsAsync(int count = 10);
        Task<IEnumerable<CommentsByDateRangeDto>> GetCommentsByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}
