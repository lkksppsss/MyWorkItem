namespace MyWorkItemApi.Models.ViewModels;

public sealed class WorkItemListItemViewModel
{
    public long Id { get; init; }
    public required string Title { get; init; }
    public DateTime CreatedAt { get; init; }
    public bool IsConfirmed { get; init; }
}
