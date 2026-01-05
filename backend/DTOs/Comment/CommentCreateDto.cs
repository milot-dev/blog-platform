using System.ComponentModel.DataAnnotations;

namespace BlogPlatform.DTOs.Comment
{
    public class CommentCreateDto
    {
        [Required]
        [StringLength(1000, MinimumLength = 1)]
        public string Content { get; set; } = string.Empty;

        [Required]
        public Guid PostId { get; set; }
    }
}
