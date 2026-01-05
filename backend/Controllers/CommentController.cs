using BlogPlatform.DTOs.Comment;
using BlogPlatform.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Models;

namespace BlogPlatform.Controllers
{
    public class CommentController : Controller
    {
        private readonly ICommentService _commentService;
        private readonly UserManager<ApplicationUser> _userManager;

        public CommentController(ICommentService commentService, UserManager<ApplicationUser> userManager)
        {
            _commentService = commentService;
            _userManager = userManager;
        }

        // POST: /Comment/Create
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CommentCreateDto createDto)
        {
            if (!ModelState.IsValid)
            {
                return RedirectToAction("Details", "Post", new { id = createDto.PostId });
            }

            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return Unauthorized();
                }

                await _commentService.CreateCommentAsync(createDto, user.Id);
                return RedirectToAction("Details", "Post", new { id = createDto.PostId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Details", "Post", new { id = createDto.PostId });
            }
        }

        // GET: /Comment/Edit/{id}
        [Authorize]
        public async Task<IActionResult> Edit(Guid id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return Unauthorized();
            }

            var comment = await _commentService.GetCommentByIdAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            // Check ownership unless user is admin
            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && comment.AuthorId != user.Id)
            {
                return Forbid();
            }

            var updateDto = new CommentUpdateDto
            {
                Id = comment.Id,
                Content = comment.Content
            };

            return View(updateDto);
        }

        // POST: /Comment/Edit/{id}
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(CommentUpdateDto updateDto)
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
                var comment = await _commentService.UpdateCommentAsync(updateDto, user.Id, isAdmin);

                if (comment == null)
                {
                    return NotFound();
                }

                return RedirectToAction("Details", "Post", new { id = comment.PostId });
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

        // POST: /Comment/Delete/{id}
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

                // Get comment first to get post ID for redirect
                var comment = await _commentService.GetCommentByIdAsync(id);
                if (comment == null)
                {
                    return NotFound();
                }

                var isAdmin = User.IsInRole("Admin");
                var result = await _commentService.DeleteCommentAsync(id, user.Id, isAdmin);

                if (!result)
                {
                    return NotFound();
                }

                return RedirectToAction("Details", "Post", new { id = comment.PostId });
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }
    }
}
