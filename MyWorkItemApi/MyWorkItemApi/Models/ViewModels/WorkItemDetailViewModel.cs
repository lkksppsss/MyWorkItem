namespace MyWorkItemApi.Models.ViewModels;

public sealed class WorkItemDetailViewModel
{
    public long Id { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public bool IsConfirmed { get; init; }
}
