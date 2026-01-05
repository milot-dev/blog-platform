using BlogPlatform.DTOs.Reports;
using BlogPlatform.Models;

namespace BlogPlatform.Repositories
{
    public interface IUserRepository
    {
        Task<ApplicationUser?> GetByIdAsync(Guid id);
        Task<ApplicationUser?> GetByEmailAsync(string email);
        Task<ApplicationUser?> GetByUsernameAsync(string username);
        Task<IEnumerable<ApplicationUser>> GetAllUsersAsync();
        Task<IEnumerable<ApplicationUser>> GetActiveUsersAsync();
        Task<IEnumerable<PostsPerUserDto>> GetPostsPerUserAsync();
        Task UpdateUserAsync(ApplicationUser user);
        Task DeactivateUserAsync(Guid userId);
        Task ActivateUserAsync(Guid userId);
        Task<bool> IsEmailTakenAsync(string email, Guid? excludeUserId = null);
        Task<bool> IsUsernameTakenAsync(string username, Guid? excludeUserId = null);
    }
}
