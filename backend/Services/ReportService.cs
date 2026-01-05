using BlogPlatform.DTOs.Reports;
using BlogPlatform.Repositories;

namespace BlogPlatform.Services
{
    public class ReportService : IReportService
    {
        private readonly IPostRepository _postRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICommentRepository _commentRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ReportService(IPostRepository postRepository, IUserRepository userRepository,
            ICommentRepository commentRepository, ICategoryRepository categoryRepository)
        {
            _postRepository = postRepository;
            _userRepository = userRepository;
            _commentRepository = commentRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<PostsPerCategoryDto>> GetPostsPerCategoryAsync()
        {
            var categories = await _categoryRepository.GetCategoriesWithPostCountAsync();

            return categories.Select(c => new PostsPerCategoryDto
            {
                CategoryId = c.Id,
                CategoryName = c.Name,
                TotalPosts = c.Posts?.Count ?? 0,
                PublishedPosts = c.Posts?.Count(p => p.IsPublished) ?? 0,
                DraftPosts = c.Posts?.Count(p => !p.IsPublished) ?? 0
            });
        }

        public async Task<IEnumerable<PostsPerUserDto>> GetPostsPerUserAsync()
        {
            return await _userRepository.GetPostsPerUserAsync();
        }

        public async Task<IEnumerable<MostCommentedPostsDto>> GetMostCommentedPostsAsync(int count = 10)
        {
            var posts = await _postRepository.GetMostCommentedPostsAsync(count);

            return posts.Select(p => new MostCommentedPostsDto
            {
                PostId = p.Id,
                PostTitle = p.Title,
                AuthorName = p.Author?.FullName ?? "Unknown",
                CategoryName = p.Category?.Name ?? "Uncategorized",
                CommentsCount = p.Comments?.Count ?? 0,
                CreatedAt = p.CreatedAt
            });
        }

        public async Task<IEnumerable<CommentsByDateRangeDto>> GetCommentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _commentRepository.GetCommentsByDateRangeAsync(startDate, endDate);
        }
    }
}
