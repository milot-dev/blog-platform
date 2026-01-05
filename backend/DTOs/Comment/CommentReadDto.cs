namespace BlogPlatform.DTOs.Comment
{
    public class CommentReadDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsApproved { get; set; }

        // Post information
        public Guid PostId { get; set; }
        public string PostTitle { get; set; } = string.Empty;

        // Author information
        public Guid AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorEmail { get; set; } = string.Empty;
    }
}
