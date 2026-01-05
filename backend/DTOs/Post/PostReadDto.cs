using BlogPlatform.DTOs.Category;

namespace BlogPlatform.DTOs.Post
{
    public class PostReadDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Excerpt { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsPublished { get; set; }
        public DateTime? PublishedAt { get; set; }

        // Author information
        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;

        // Category information
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        // Comments count
        public int CommentsCount { get; set; }
    }
}
