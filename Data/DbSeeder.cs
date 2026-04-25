using UserManagementAPI.Models;

namespace UserManagementAPI.Data;

/// <summary>
/// Seeds a handful of users into the in-memory database at startup so the API
/// can be exercised immediately without needing to POST first.
/// </summary>
public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Users.Any())
            return; // Already seeded – avoid duplicates on hot-reload

        context.Users.AddRange(
            new User
            {
                Name = "Alice Johnson",
                Email = "alice@example.com",
                Password = "alice123",
                CreatedAt = DateTime.UtcNow.AddDays(-10)
            },
            new User
            {
                Name = "Bob Smith",
                Email = "bob@example.com",
                Password = "bobpass",
                CreatedAt = DateTime.UtcNow.AddDays(-5)
            }
        );

        context.SaveChanges();
    }
}
