using BlogPlatform.Data;
using BlogPlatform.DTOs.Reports;
using BlogPlatform.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserRepository(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<ApplicationUser?> GetByIdAsync(Guid id)
        {
            return await _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Comments)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<ApplicationUser?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Comments)
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<ApplicationUser?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Comments)
                .FirstOrDefaultAsync(u => u.UserName == username);
        }

        public async Task<IEnumerable<ApplicationUser>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Comments)
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync()
        {
            return await _context.Users
                .Include(u => u.Posts)
                .Include(u => u.Comments)
                .Where(u => u.IsActive)
                .OrderBy(u => u.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<PostsPerUserDto>> GetPostsPerUserAsync()
        {
            return await _context.Users
                .Include(u => u.Posts)
                .Select(u => new PostsPerUserDto
                {
                    UserId = u.Id,
                    UserName = u.UserName!,
                    FullName = u.FullName,
                    TotalPosts = u.Posts.Count,
                    PublishedPosts = u.Posts.Count(p => p.IsPublished),
                    DraftPosts = u.Posts.Count(p => !p.IsPublished)
                })
                .OrderByDescending(dto => dto.TotalPosts)
                .ToListAsync();
        }

        public async Task UpdateUserAsync(ApplicationUser user)
        {
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task DeactivateUserAsync(Guid userId)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.IsActive = false;
                user.UpdatedAt = DateTime.UtcNow;
                await UpdateUserAsync(user);
            }
        }

        public async Task ActivateUserAsync(Guid userId)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.IsActive = true;
                user.UpdatedAt = DateTime.UtcNow;
                await UpdateUserAsync(user);
            }
        }

        public async Task<bool> IsEmailTakenAsync(string email, Guid? excludeUserId = null)
        {
            var query = _context.Users.Where(u => u.Email == email);
            if (excludeUserId.HasValue)
            {
                query = query.Where(u => u.Id != excludeUserId.Value);
            }
            return await query.AnyAsync();
        }

        public async Task<bool> IsUsernameTakenAsync(string username, Guid? excludeUserId = null)
        {
            var query = _context.Users.Where(u => u.UserName == username);
            if (excludeUserId.HasValue)
            {
                query = query.Where(u => u.Id != excludeUserId.Value);
            }
            return await query.AnyAsync();
        }
    }
}
