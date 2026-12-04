using System.ComponentModel.DataAnnotations;

namespace MyWorkItemApi.Models.Dtos;

public sealed class ConfirmWorkItemsRequest
{
    [Required, MinLength(1)]
    public long[] WorkItemIds { get; init; } = [];
}
