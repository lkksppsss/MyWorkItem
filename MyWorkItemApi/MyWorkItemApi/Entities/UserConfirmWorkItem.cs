namespace MyWorkItemApi.Entities;

public sealed class UserConfirmWorkItem
{
    public long Id { get; set; }
    public long UserId { get; set; }
    public long WorkItemId { get; set; }
    public DateTime ConfirmedAt { get; init; }
}
