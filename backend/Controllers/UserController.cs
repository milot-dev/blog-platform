using BlogPlatform.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Models;

namespace BlogPlatform.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly IPostService _postService;
        private readonly ICommentService _commentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserController(IPostService postService, ICommentService commentService, UserManager<ApplicationUser> userManager)
        {
            _postService = postService;
            _commentService = commentService;
            _userManager = userManager;
        }

        // GET: /User/Dashboard
        public async Task<IActionResult> Dashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var posts = await _postService.GetPostsByCurrentUserAsync(user.Id);
            var comments = await _commentService.GetCommentsByCurrentUserAsync(user.Id);

            ViewBag.Posts = posts;
            ViewBag.Comments = comments;

            return View(user);
        }

        // GET: /User/MyPosts
        public async Task<IActionResult> MyPosts()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var posts = await _postService.GetPostsByCurrentUserAsync(user.Id);
            return View(posts);
        }
    }
}
