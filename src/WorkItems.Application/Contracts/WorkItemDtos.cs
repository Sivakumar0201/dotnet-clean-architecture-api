namespace WorkItems.Application.Contracts;

public sealed record CreateWorkItemRequest(string Title, string? Description);
public sealed record UpdateWorkItemRequest(string Title, string? Description, bool IsCompleted);
public sealed record WorkItemResponse(int Id, string Title, string? Description, bool IsCompleted, DateTime CreatedUtc);
