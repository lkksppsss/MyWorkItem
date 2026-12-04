using System.ComponentModel.DataAnnotations;

namespace MyWorkItemApi.Models.Dtos;

public sealed class LoginRequest
{
    [Required, StringLength(100)]
    public string LoginName { get; init; } = "";

    [Required, StringLength(256)]
    public string Password { get; init; } = "";
}
