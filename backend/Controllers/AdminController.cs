using BlogPlatform.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Models;

namespace BlogPlatform.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ICategoryService _categoryService;
        private readonly IPostService _postService;
        private readonly ICommentService _commentService;
        private readonly IUserService _userService;
        private readonly IReportService _reportService;

        public AdminController(
            ICategoryService categoryService,
            IPostService postService,
            ICommentService commentService,
            IUserService userService,
            IReportService reportService)
        {
            _categoryService = categoryService;
            _postService = postService;
            _commentService = commentService;
            _userService = userService;
            _reportService = reportService;
        }

        // GET: /Admin/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            // Get summary statistics
            var categories = await _categoryService.GetAllCategoriesAsync();
            var publishedPosts = await _postService.GetPublishedPostsAsync();
            var unapprovedComments = await _commentService.GetUnapprovedCommentsAsync();
            var users = await _userService.GetAllUsersAsync();

            ViewBag.TotalCategories = categories.Count();
            ViewBag.TotalPosts = publishedPosts.Count();
            ViewBag.UnapprovedComments = unapprovedComments.Count();
            ViewBag.TotalUsers = users.Count();

            return View();
        }

        // GET: /Admin/Categories
        public async Task<IActionResult> Categories()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            return View(categories);
        }

        // GET: /Admin/Posts
        public async Task<IActionResult> Posts()
        {
            var posts = await _postService.GetAllPostsAsync();
            return View(posts);
        }

        // GET: /Admin/Comments
        public async Task<IActionResult> Comments()
        {
            var comments = await _commentService.GetUnapprovedCommentsAsync();
            return View(comments);
        }

        // GET: /Admin/Users
        public async Task<IActionResult> Users()
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        // GET: /Admin/Reports
        public async Task<IActionResult> Reports()
        {
            return View();
        }

        // GET: /Admin/Reports/PostsPerCategory
        public async Task<IActionResult> PostsPerCategory()
        {
            var report = await _reportService.GetPostsPerCategoryAsync();
            return View(report);
        }

        // GET: /Admin/Reports/PostsPerUser
        public async Task<IActionResult> PostsPerUser()
        {
            var report = await _reportService.GetPostsPerUserAsync();
            return View(report);
        }

        // GET: /Admin/Reports/MostCommentedPosts
        public async Task<IActionResult> MostCommentedPosts()
        {
            var report = await _reportService.GetMostCommentedPostsAsync();
            return View(report);
        }

        // GET: /Admin/Reports/CommentsByDateRange
        public async Task<IActionResult> CommentsByDateRange(DateTime? startDate, DateTime? endDate)
        {
            if (!startDate.HasValue) startDate = DateTime.UtcNow.AddDays(-30);
            if (!endDate.HasValue) endDate = DateTime.UtcNow;

            // Ensure dates are in UTC for PostgreSQL compatibility
            var startUtc = startDate.Value.ToUniversalTime();
            var endUtc = endDate.Value.ToUniversalTime();

            var report = await _reportService.GetCommentsByDateRangeAsync(startUtc, endUtc);
            ViewBag.StartDate = startUtc.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endUtc.ToString("yyyy-MM-dd");

            return View(report);
        }

        // POST: /Admin/Comments/Approve/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveComment(Guid id)
        {
            var result = await _commentService.ApproveCommentAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction("Comments");
        }

        // POST: /Admin/Comments/Reject/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectComment(Guid id)
        {
            var result = await _commentService.RejectCommentAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction("Comments");
        }

        // POST: /Admin/Users/Deactivate/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeactivateUser(Guid id)
        {
            var result = await _userService.DeactivateUserAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction("Users");
        }

        // POST: /Admin/Users/Activate/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ActivateUser(Guid id)
        {
            var result = await _userService.ActivateUserAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return RedirectToAction("Users");
        }
    }
}
