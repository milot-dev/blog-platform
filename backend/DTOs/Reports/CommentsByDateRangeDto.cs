namespace BlogPlatform.DTOs.Reports
{
    public class CommentsByDateRangeDto
    {
        public DateTime Date { get; set; }
        public int CommentsCount { get; set; }
        public int ApprovedComments { get; set; }
        public int UnapprovedComments { get; set; }
    }
}
