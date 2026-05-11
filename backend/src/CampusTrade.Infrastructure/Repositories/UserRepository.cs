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

    public Task<User?> GetByStudentIdAsync(string studentId, CancellationToken ct = default) =>
        db.Users.AsNoTracking().FirstOrDefaultAsync(x => x.StudentId == studentId, ct);

    public Task<User?> GetByStudentIdTrackedAsync(string studentId, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(x => x.StudentId == studentId, ct);

    public Task<User?> GetByPasswordResetTokenAsync(string token, CancellationToken ct = default) =>
        db.Users.FirstOrDefaultAsync(x => x.PasswordResetToken == token, ct);

    public void Add(User user) => db.Users.Add(user);
}
