using System.ComponentModel.DataAnnotations;

namespace MyWorkItemApi.Models.Dtos;

public sealed class SaveWorkItemRequest
{
    [Required, StringLength(200)]
    public string Title { get; init; } = "";

    public string? Description { get; init; }
}
