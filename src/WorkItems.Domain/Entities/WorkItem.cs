namespace WorkItems.Domain.Entities;

public sealed class WorkItem
{
    private WorkItem() { }

    public WorkItem(string title, string? description)
    {
        SetTitle(title);
        Description = description?.Trim();
        CreatedUtc = DateTime.UtcNow;
        IsCompleted = false;
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsCompleted { get; private set; }
    public DateTime CreatedUtc { get; private set; }

    public void Update(string title, string? description, bool isCompleted)
    {
        SetTitle(title);
        Description = description?.Trim();
        IsCompleted = isCompleted;
    }

    private void SetTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("A title is required.", nameof(title));

        if (title.Trim().Length > 120)
            throw new ArgumentException("Title cannot exceed 120 characters.", nameof(title));

        Title = title.Trim();
    }
}
