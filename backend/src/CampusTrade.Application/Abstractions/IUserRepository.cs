using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<User?> GetByStudentIdAsync(string studentId, CancellationToken ct = default);
    Task<User?> GetByStudentIdTrackedAsync(string studentId, CancellationToken ct = default);
    Task<User?> GetByPasswordResetTokenAsync(string token, CancellationToken ct = default);
    void Add(User user);
}
