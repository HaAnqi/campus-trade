using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByStudentIdAsync(string studentId, CancellationToken ct = default);
    Task<User?> GetByStudentIdTrackedAsync(string studentId, CancellationToken ct = default);
    Task<User?> GetByPasswordResetTokenAsync(string token, CancellationToken ct = default);
    Task<IReadOnlyList<User>> ListAsync(string? role, bool? isActive, CancellationToken ct = default);
    Task UpdateStatusAsync(int id, bool isActive, CancellationToken ct = default);
    Task TouchLastActiveAsync(int userId, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    void Add(User user);
}
