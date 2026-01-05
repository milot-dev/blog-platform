namespace BlogPlatform.DTOs.Post
{
    public class PostSearchDto
    {
        public string? Title { get; set; }
        public Guid? CategoryId { get; set; }
        public Guid? AuthorId { get; set; }
        public bool? IsPublished { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? SortBy { get; set; } // "title", "createdAt", "updatedAt", "author", "category"
        public string? SortDirection { get; set; } // "asc", "desc"
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
