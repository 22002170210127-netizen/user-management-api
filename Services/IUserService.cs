using UserManagementAPI.DTOs;

namespace UserManagementAPI.Services;

/// <summary>
/// Encapsulates all business logic for user management.
/// Controllers depend only on this interface – never on repositories directly.
/// </summary>
public interface IUserService
{
    Task<IEnumerable<UserResponseDto>> GetAllUsersAsync();
    Task<UserResponseDto?> GetUserByIdAsync(int id);
    Task<UserResponseDto> CreateUserAsync(CreateUserDto dto);
    Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto dto);
    Task<bool> DeleteUserAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
}