using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class AddressRepository(AppDbContext db) : IAddressRepository
{
    public async Task<List<Address>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await db.Addresses
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.IsDefault)
            .ThenByDescending(a => a.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<Address?> GetByIdAsync(int addressId, CancellationToken ct = default)
    {
        return await db.Addresses.FindAsync([addressId], ct);
    }

    public async Task AddAsync(Address address, CancellationToken ct = default)
    {
        if (address.IsDefault)
        {
            var otherDefaults = await db.Addresses
                .Where(a => a.UserId == address.UserId && a.IsDefault)
                .ToListAsync(ct);
            foreach (var addr in otherDefaults)
            {
                addr.IsDefault = false;
            }
        }
        db.Addresses.Add(address);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Address address, CancellationToken ct = default)
    {
        if (address.IsDefault)
        {
            var otherDefaults = await db.Addresses
                .Where(a => a.UserId == address.UserId && a.AddressId != address.AddressId && a.IsDefault)
                .ToListAsync(ct);
            foreach (var addr in otherDefaults)
            {
                addr.IsDefault = false;
            }
        }
        db.Addresses.Update(address);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int addressId, CancellationToken ct = default)
    {
        var address = await db.Addresses.FindAsync([addressId], ct);
        if (address != null)
        {
            db.Addresses.Remove(address);
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task SetDefaultAsync(int userId, int addressId, CancellationToken ct = default)
    {
        var addresses = await db.Addresses
            .Where(a => a.UserId == userId)
            .ToListAsync(ct);
        
        foreach (var addr in addresses)
        {
            addr.IsDefault = addr.AddressId == addressId;
        }
        await db.SaveChangesAsync(ct);
    }
}
