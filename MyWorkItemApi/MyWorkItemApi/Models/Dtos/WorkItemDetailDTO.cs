using MyWorkItemApi.Entities;

namespace MyWorkItemApi.Models.Dtos;

public sealed class WorkItemDetailDTO
{
    public required WorkItem Item { get; init; }
    public bool IsConfirmed { get; init; }
}
