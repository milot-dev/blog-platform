using System.ComponentModel.DataAnnotations;

namespace BlogPlatform.DTOs.Post
{
    public class PostUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(10000, MinimumLength = 1)]
        public string Content { get; set; } = string.Empty;

        [StringLength(500)]
        public string Excerpt { get; set; } = string.Empty;

        public bool IsPublished { get; set; }

        [Required]
        public Guid CategoryId { get; set; }
    }
}
