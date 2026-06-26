using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(x => x.UserId == id, ct);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Username == username, ct);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(
            x => x.Email != null && x.Email.ToLower() == email.ToLower(),
            ct);

    public Task<User?> GetByStudentIdAsync(string studentId, CancellationToken ct = default) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.StudentId == studentId, ct);

    public Task<User?> GetByStudentIdTrackedAsync(string studentId, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(x => x.StudentId == studentId, ct);

    public Task<User?> GetByPasswordResetTokenAsync(string token, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(x => x.PasswordResetToken == token, ct);

    public async Task<IReadOnlyList<User>> ListAsync(string? role, bool? isActive, CancellationToken ct = default)
    {
        var query = db.Users.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.Role == role);
        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);
        return await query.OrderByDescending(u => u.CreatedAt).ToListAsync(ct);
    }

    public async Task UpdateStatusAsync(int id, bool isActive, CancellationToken ct = default)
    {
        await db.Users
            .Where(u => u.UserId == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.IsActive, isActive)
                .SetProperty(u => u.UpdatedAt, DateTime.UtcNow), ct);
    }

    public Task TouchLastActiveAsync(int userId, CancellationToken ct = default) =>
        db.Users
            .Where(u => u.UserId == userId)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.LastActiveAt, DateTime.UtcNow)
                .SetProperty(u => u.UpdatedAt, DateTime.UtcNow), ct);

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync(id, ct);
        if (user != null)
        {
            db.Users.Remove(user);
            await db.SaveChangesAsync(ct);
        }
    }

    public void Add(User user) => db.Users.Add(user);
}
