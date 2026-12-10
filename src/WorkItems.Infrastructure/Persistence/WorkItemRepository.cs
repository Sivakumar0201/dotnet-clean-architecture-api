using Microsoft.EntityFrameworkCore;
using WorkItems.Application.Abstractions;
using WorkItems.Domain.Entities;

namespace WorkItems.Infrastructure.Persistence;

public sealed class WorkItemRepository(WorkItemsDbContext db) : IWorkItemRepository
{
    public async Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken ct) =>
        await db.WorkItems.AsNoTracking().OrderByDescending(x => x.CreatedUtc).ToListAsync(ct);

    public Task<WorkItem?> GetByIdAsync(int id, CancellationToken ct) =>
        db.WorkItems.FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task AddAsync(WorkItem item, CancellationToken ct) =>
        await db.WorkItems.AddAsync(item, ct);

    public Task<bool> DeleteAsync(WorkItem item, CancellationToken ct)
    {
        db.WorkItems.Remove(item);
        return Task.FromResult(true);
    }

    public Task SaveChangesAsync(CancellationToken ct) => db.SaveChangesAsync(ct);
}
