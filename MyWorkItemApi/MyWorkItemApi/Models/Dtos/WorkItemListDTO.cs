namespace MyWorkItemApi.Models.Dtos;

public sealed class WorkItemListDTO
{
    public long Id { get; init; }
    public required string Title { get; init; }
    public DateTime CreatedAt { get; init; }
    public bool IsConfirmed { get; init; }
}
