using WorkItems.Domain.Entities;

namespace WorkItems.Application.Abstractions;

public interface IWorkItemRepository
{
    Task<IReadOnlyList<WorkItem>> GetAllAsync(CancellationToken cancellationToken);
    Task<WorkItem?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(WorkItem item, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(WorkItem item, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
