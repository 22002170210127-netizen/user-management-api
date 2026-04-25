using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Repositories;

/// <summary>
/// Concrete EF Core implementation of <see cref="IUserRepository"/>.
/// All methods are async to avoid blocking thread-pool threads on I/O.
/// </summary>
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    // ─────────────────────────────────────────────────────────────────────────
    // READ
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<IEnumerable<User>> GetAllAsync()
        => await _context.Users
                         .OrderBy(u => u.Id)
                         .AsNoTracking()
                         .ToListAsync();

    public async Task<User?> GetByIdAsync(int id)
        => await _context.Users
                         .AsNoTracking()
                         .FirstOrDefaultAsync(u => u.Id == id);

    public async Task<User?> GetByEmailAsync(string email)
        => await _context.Users
                         .AsNoTracking()
                         .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());

    public async Task<bool> ExistsAsync(int id)
        => await _context.Users.AnyAsync(u => u.Id == id);

    public async Task<bool> EmailExistsAsync(string email, int? excludeUserId = null)
        => await _context.Users.AnyAsync(u =>
            u.Email.ToLower() == email.ToLower() &&
            (!excludeUserId.HasValue || u.Id != excludeUserId.Value));

    // ─────────────────────────────────────────────────────────────────────────
    // WRITE
    // ─────────────────────────────────────────────────────────────────────────

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<User> UpdateAsync(User user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task DeleteAsync(User user)
    {
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }
}
