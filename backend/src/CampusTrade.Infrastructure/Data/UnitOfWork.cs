using CampusTrade.Application.Abstractions;
using CampusTrade.Application.Common;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Data;

public class UnitOfWork(AppDbContext db) : IUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new AppException("数据已被他人修改或库存并发冲突，请刷新后重试", 409);
        }
    }
}
