using CampusTrade.Application.Abstractions;
using CampusTrade.Domain.Entities;
using CampusTrade.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusTrade.Infrastructure.Repositories;

public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct = default) =>
        await db.Categories.AsNoTracking().OrderBy(x => x.SortOrder).ThenBy(x => x.CategoryId).ToListAsync(ct);

    public async Task<Category?> GetByIdAsync(int id, CancellationToken ct = default) =>
        await db.Categories.FindAsync(id, ct);

    public async Task<Category?> GetByNameAsync(string name, CancellationToken ct = default) =>
        await db.Categories.FirstOrDefaultAsync(c => c.Name == name, ct);

    public async Task AddAsync(Category category, CancellationToken ct = default)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Category category, CancellationToken ct = default)
    {
        db.Categories.Update(category);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var category = await db.Categories.FindAsync(id, ct);
        if (category != null)
        {
            db.Categories.Remove(category);
            await db.SaveChangesAsync(ct);
        }
    }
}
