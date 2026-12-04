namespace MyWorkItemApi.Models.ViewModels;

public sealed class SessionViewModel
{
    public required string LoginName { get; init; }
    public bool CanManage { get; init; }
}
