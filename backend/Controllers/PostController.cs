using BlogPlatform.DTOs.Post;
using BlogPlatform.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BlogPlatform.Controllers
{
    public class PostController : Controller
    {
        private readonly IPostService _postService;
        private readonly ICommentService _commentService;
        private readonly ICategoryService _categoryService;
        private readonly UserManager<ApplicationUser> _userManager;

        public PostController(IPostService postService, ICommentService commentService, ICategoryService categoryService, UserManager<ApplicationUser> userManager)
        {
            _postService = postService;
            _commentService = commentService;
            _categoryService = categoryService;
            _userManager = userManager;
        }

        // GET: /Post/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            var post = await _postService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            var comments = await _commentService.GetCommentsByPostAsync(id);
            ViewBag.Comments = comments;

            return View(post);
        }

        // GET: /Post/Create
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // POST: /Post/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PostCreateDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return View(createDto);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return Unauthorized();
                }

                var post = await _postService.CreatePostAsync(createDto, user.Id);
                return RedirectToAction("Details", new { id = post.Id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(createDto);
            }
        }

        // GET: /Post/Edit/{id}
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var post = await _postService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            // Check ownership unless user is admin
            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && post.AuthorId != user.Id)
            {
                return Forbid();
            }

            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", post.CategoryId);

            var updateDto = new PostUpdateDto
            {
                Id = post.Id,
                Title = post.Title,
                Content = post.Content,
                Excerpt = post.Excerpt,
                IsPublished = post.IsPublished,
                CategoryId = post.CategoryId
            };

            return View(updateDto);
        }

        // POST: /Post/Edit/{id}
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PostUpdateDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                return View(updateDto);
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return Unauthorized();
                }

                var isAdmin = User.IsInRole("Admin");
                var post = await _postService.UpdatePostAsync(updateDto, user.Id, isAdmin);

                if (post == null)
                {
                    return NotFound();
                }

                return RedirectToAction("Details", new { id = post.Id });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(updateDto);
            }
        }

        // POST: /Post/Delete/{id}
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return Unauthorized();
                }

                var isAdmin = User.IsInRole("Admin");
                var result = await _postService.DeletePostAsync(id, user.Id, isAdmin);

                if (!result)
                {
                    return NotFound();
                }

                return RedirectToAction("Index", "Home");
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        // GET: /Post/Search
        public async Task<IActionResult> Search(PostSearchDto searchDto)
        {
            var categories = await _categoryService.GetAllCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", searchDto.CategoryId);

            var (posts, totalCount) = await _postService.SearchPostsAsync(searchDto);

            ViewBag.SearchDto = searchDto;
            ViewBag.TotalCount = totalCount;

            return View(posts);
        }
    }
}
