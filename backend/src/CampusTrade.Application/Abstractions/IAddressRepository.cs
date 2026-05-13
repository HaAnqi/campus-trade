using CampusTrade.Domain.Entities;

namespace CampusTrade.Application.Abstractions;

public interface IAddressRepository
{
    Task<List<Address>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<Address?> GetByIdAsync(int addressId, CancellationToken ct = default);
    Task AddAsync(Address address, CancellationToken ct = default);
    Task UpdateAsync(Address address, CancellationToken ct = default);
    Task DeleteAsync(int addressId, CancellationToken ct = default);
    Task SetDefaultAsync(int userId, int addressId, CancellationToken ct = default);
}
