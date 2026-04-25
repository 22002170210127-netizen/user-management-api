using UserManagementAPI.DTOs;
using UserManagementAPI.Models;
using UserManagementAPI.Repositories;

namespace UserManagementAPI.Services;

/// <summary>
/// Implements all business rules for the user domain.
/// Maps between DTOs and entities so neither the controller nor the repository
/// has to know about the other's types.
/// </summary>
public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly ILogger<UserService> _logger;

    public UserService(IUserRepository repository, ILogger<UserService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // QUERIES
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync()
    {
        _logger.LogInformation("Fetching all users.");
        var users = await _repository.GetAllAsync();
        return users.Select(MapToResponseDto);
    }

    public async Task<UserResponseDto?> GetUserByIdAsync(int id)
    {
        _logger.LogInformation("Fetching user with ID {UserId}.", id);
        var user = await _repository.GetByIdAsync(id);
        return user is null ? null : MapToResponseDto(user);
    }

    public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        => await _repository.EmailExistsAsync(email, excludeUserId);

    // ─────────────────────────────────────────────────────────────────────────
    // COMMANDS
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<UserResponseDto> CreateUserAsync(CreateUserDto dto)
    {
        _logger.LogInformation("Creating user with email {Email}.", dto.Email);

        // Business rule: email must be unique across all users
        if (await _repository.EmailExistsAsync(dto.Email))
            throw new InvalidOperationException($"A user with email '{dto.Email}' already exists.");

        var user = new User
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Password = dto.Password,   // Hash in production!
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(user);
        _logger.LogInformation("User created successfully with ID {UserId}.", created.Id);
        return MapToResponseDto(created);
    }

    public async Task<UserResponseDto?> UpdateUserAsync(int id, UpdateUserDto dto)
    {
        _logger.LogInformation("Updating user with ID {UserId}.", id);

        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            _logger.LogWarning("Update failed – user with ID {UserId} not found.", id);
            return null;
        }

        // Business rule: new email must not clash with another user's email
        if (!string.Equals(existing.Email, dto.Email.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            if (await _repository.EmailExistsAsync(dto.Email, excludeUserId: id))
                throw new InvalidOperationException($"Email '{dto.Email}' is already in use.");
        }

        existing.Name = dto.Name.Trim();
        existing.Email = dto.Email.Trim().ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(dto.Password))
            existing.Password = dto.Password;   // Hash in production!

        var updated = await _repository.UpdateAsync(existing);
        _logger.LogInformation("User with ID {UserId} updated successfully.", id);
        return MapToResponseDto(updated);
    }

    public async Task<bool> DeleteUserAsync(int id)
    {
        _logger.LogInformation("Deleting user with ID {UserId}.", id);

        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            _logger.LogWarning("Delete failed – user with ID {UserId} not found.", id);
            return false;
        }

        await _repository.DeleteAsync(existing);
        _logger.LogInformation("User with ID {UserId} deleted.", id);
        return true;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // PRIVATE HELPERS
    // ─────────────────────────────────────────────────────────────────────────

    private static UserResponseDto MapToResponseDto(User user) => new()
    {
        Id = user.Id,
        Name = user.Name,
        Email = user.Email,
        CreatedAt = user.CreatedAt
    };
}
