using WorkItems.Application.Abstractions;
using WorkItems.Application.Contracts;
using WorkItems.Domain.Entities;

namespace WorkItems.Application.Services;

public sealed class WorkItemService(IWorkItemRepository repository)
{
    public async Task<IReadOnlyList<WorkItemResponse>> GetAllAsync(CancellationToken ct)
    {
        var items = await repository.GetAllAsync(ct);
        return items.Select(Map).ToArray();
    }

    public async Task<WorkItemResponse?> GetByIdAsync(int id, CancellationToken ct)
    {
        var item = await repository.GetByIdAsync(id, ct);
        return item is null ? null : Map(item);
    }

    public async Task<WorkItemResponse> CreateAsync(CreateWorkItemRequest request, CancellationToken ct)
    {
        var item = new WorkItem(request.Title, request.Description);
        await repository.AddAsync(item, ct);
        await repository.SaveChangesAsync(ct);
        return Map(item);
    }

    public async Task<WorkItemResponse?> UpdateAsync(int id, UpdateWorkItemRequest request, CancellationToken ct)
    {
        var item = await repository.GetByIdAsync(id, ct);
        if (item is null) return null;

        item.Update(request.Title, request.Description, request.IsCompleted);
        await repository.SaveChangesAsync(ct);
        return Map(item);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        var item = await repository.GetByIdAsync(id, ct);
        if (item is null) return false;

        await repository.DeleteAsync(item, ct);
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private static WorkItemResponse Map(WorkItem item) =>
        new(item.Id, item.Title, item.Description, item.IsCompleted, item.CreatedUtc);
}
