namespace BlogPlatform.DTOs.Reports
{
    public class MostCommentedPostsDto
    {
        public Guid PostId { get; set; }
        public string PostTitle { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int CommentsCount { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
