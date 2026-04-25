using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories;

/// <summary>
/// Abstracts all database access for Users.
/// The service layer depends on this interface, making the repository easily
/// replaceable (e.g., swap InMemory for SQL Server) and unit-testable via mocks.
/// </summary>
public interface IUserRepository
{
    Task<IEnumerable<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<User> CreateAsync(User user);
    Task<User> UpdateAsync(User user);
    Task DeleteAsync(User user);
    Task<bool> ExistsAsync(int id);
    Task<bool> EmailExistsAsync(string email, int? excludeUserId = null);
}