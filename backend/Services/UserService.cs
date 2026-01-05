using BlogPlatform.DTOs.User;
using BlogPlatform.Models;
using BlogPlatform.Repositories;
using Microsoft.AspNetCore.Identity;

namespace BlogPlatform.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public UserService(IUserRepository userRepository, UserManager<ApplicationUser> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<UserReadDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user != null ? await MapToReadDto(user) : null;
        }

        public async Task<IEnumerable<UserReadDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            var userDtos = new List<UserReadDto>();

            foreach (var user in users)
            {
                userDtos.Add(await MapToReadDto(user));
            }

            return userDtos;
        }

        public async Task<IEnumerable<UserReadDto>> GetActiveUsersAsync()
        {
            var users = await _userRepository.GetActiveUsersAsync();
            var userDtos = new List<UserReadDto>();

            foreach (var user in users)
            {
                userDtos.Add(await MapToReadDto(user));
            }

            return userDtos;
        }

        public async Task<bool> DeactivateUserAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return false;
            }

            await _userRepository.DeactivateUserAsync(id);
            return true;
        }

        public async Task<bool> ActivateUserAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null)
            {
                return false;
            }

            await _userRepository.ActivateUserAsync(id);
            return true;
        }

        public async Task<bool> UserExistsAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return user != null;
        }

        private async Task<UserReadDto> MapToReadDto(ApplicationUser user)
        {
            var roles = await _userManager.GetRolesAsync(user);

            return new UserReadDto
            {
                Id = user.Id,
                UserName = user.UserName!,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                FullName = user.FullName,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive,
                Roles = roles.ToList(),
                PostsCount = user.Posts?.Count ?? 0,
                CommentsCount = user.Comments?.Count ?? 0
            };
        }
    }
}
