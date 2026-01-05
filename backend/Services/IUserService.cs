using BlogPlatform.DTOs.User;

namespace BlogPlatform.Services
{
    public interface IUserService
    {
        Task<UserReadDto?> GetUserByIdAsync(Guid id);
        Task<IEnumerable<UserReadDto>> GetAllUsersAsync();
        Task<IEnumerable<UserReadDto>> GetActiveUsersAsync();
        Task<bool> DeactivateUserAsync(Guid id);
        Task<bool> ActivateUserAsync(Guid id);
        Task<bool> UserExistsAsync(Guid id);
    }
}
