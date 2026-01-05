using System.ComponentModel.DataAnnotations;

namespace BlogPlatform.DTOs.Comment
{
    public class CommentUpdateDto
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 1)]
        public string Content { get; set; } = string.Empty;
    }
}
