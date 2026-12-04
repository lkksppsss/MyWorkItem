using Microsoft.EntityFrameworkCore.Storage;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Models.Dtos;
using MyWorkItemApi.Repositories.Interface;
using MyWorkItemApi.Services;
using NSubstitute;

namespace MyWorkItemApi.Tests.Services;

[TestClass]
public sealed class WorkItemServiceTests
{
    private readonly IWorkItemRepository items = Substitute.For<IWorkItemRepository>();
    private readonly IDbContextTransaction transaction = Substitute.For<IDbContextTransaction>();
    private readonly WorkItemService service;

    public WorkItemServiceTests()
    {
        items.BeginTransactionAsync(CancellationToken.None).Returns(transaction);
        service = new WorkItemService(items);
    }

    [TestMethod]
    public async Task ConfirmBatchAsync_AddsOnlyNewDistinctItemsForTheUser()
    {
        const long userId = 7;
        items.ListConfirmationStatesAsync(userId,
                Arg.Is<long[]>(ids => ids.Length == 2 && ids.Contains(10L) && ids.Contains(20L)), CancellationToken.None)
            .Returns(new List<WorkItemConfirmationDTO> { new() { Id = 10, IsConfirmed = true }, new() { Id = 20 } });

        var success = await service.ConfirmBatchAsync(userId, [10, 10, 20], CancellationToken.None);

        Assert.IsTrue(success);
        await items.Received(1).AddConfirmationsAsync(
            Arg.Is<IEnumerable<UserConfirmWorkItem>>(records =>
                records.Count() == 1 && records.All(record => record.UserId == userId && record.WorkItemId == 20)),
            CancellationToken.None);
        await transaction.Received(1).CommitAsync(CancellationToken.None);
    }

    [TestMethod]
    public async Task ConfirmBatchAsync_MissingItem_DoesNotWriteOrCommit()
    {
        items.ListConfirmationStatesAsync(7, Arg.Any<long[]>(), CancellationToken.None)
            .Returns(new List<WorkItemConfirmationDTO> { new() { Id = 10 } });

        var success = await service.ConfirmBatchAsync(7, [10, 20], CancellationToken.None);

        Assert.IsFalse(success);
        await items.DidNotReceive().AddConfirmationsAsync(
            Arg.Any<IEnumerable<UserConfirmWorkItem>>(), CancellationToken.None);
        await transaction.DidNotReceive().CommitAsync(CancellationToken.None);
    }

    [TestMethod]
    public async Task ConfirmBatchAsync_AlreadyConfirmed_SucceedsWithoutWriting()
    {
        items.ListConfirmationStatesAsync(7, Arg.Any<long[]>(), CancellationToken.None)
            .Returns(new List<WorkItemConfirmationDTO> { new() { Id = 10, IsConfirmed = true } });

        var success = await service.ConfirmBatchAsync(7, [10], CancellationToken.None);

        Assert.IsTrue(success);
        await items.DidNotReceive().AddConfirmationsAsync(
            Arg.Any<IEnumerable<UserConfirmWorkItem>>(), CancellationToken.None);
    }

    [TestMethod]
    public async Task ListAsync_MapsDateAndPersonalStateToViewModel()
    {
        var createdAt = new DateTime(2026, 1, 1);
        items.ListAsync(7, false, CancellationToken.None).Returns(new List<WorkItemListDTO>
        {
            new() { Id = 10, Title = "Review", CreatedAt = createdAt, IsConfirmed = true }
        });

        var item = (await service.ListAsync(7, false, CancellationToken.None)).Single();

        Assert.AreEqual(10L, item.Id);
        Assert.AreEqual("Review", item.Title);
        Assert.AreEqual(createdAt, item.CreatedAt);
        Assert.IsTrue(item.IsConfirmed);
    }

    [TestMethod]
    public async Task GetAsync_MapsItemAndPersonalStateToViewModel()
    {
        items.GetAsync(10, 7, CancellationToken.None).Returns(new WorkItemDetailDTO
        {
            Item = new WorkItem { Id = 10, Title = "Review", Description = "Details" },
            IsConfirmed = true
        });

        var item = await service.GetAsync(10, 7, CancellationToken.None);

        Assert.IsNotNull(item);
        Assert.AreEqual("Details", item.Description);
        Assert.IsTrue(item.IsConfirmed);
    }

    [TestMethod]
    public async Task RevokeConfirmationAsync_RemovesOnlyTheRequestingUsersConfirmation()
    {
        items.ExistsAsync(10, CancellationToken.None).Returns(true);

        var success = await service.RevokeConfirmationAsync(10, 7, CancellationToken.None);

        Assert.IsTrue(success);
        await items.Received(1).RemoveConfirmationAsync(10, 7, CancellationToken.None);
        await items.DidNotReceive().BeginTransactionAsync(CancellationToken.None);
    }

    [TestMethod]
    public async Task RevokeConfirmationAsync_MissingItem_DoesNotDelete()
    {
        items.ExistsAsync(10, CancellationToken.None).Returns(false);

        var success = await service.RevokeConfirmationAsync(10, 7, CancellationToken.None);

        Assert.IsFalse(success);
        await items.DidNotReceive().RemoveConfirmationAsync(10, 7, CancellationToken.None);
    }

    [TestMethod]
    public async Task CreateAsync_TrimsTitleAndReturnsThePersistedItem()
    {
        items.AddAsync(Arg.Do<WorkItem>(item => item.Id = 42), CancellationToken.None)
            .Returns(Task.CompletedTask);

        var item = await service.CreateAsync("  Review  ", "Details", CancellationToken.None);

        Assert.AreEqual(42L, item.Id);
        Assert.AreEqual("Review", item.Title);
        Assert.AreEqual("Details", item.Description);
        Assert.AreEqual(item.CreatedAt, item.UpdatedAt);
        Assert.IsFalse(item.IsConfirmed);
    }

    [TestMethod]
    [DataRow(1, true)]
    [DataRow(0, false)]
    public async Task UpdateAsync_ReportsWhetherTheItemWasUpdated(int affectedRows, bool expectedSuccess)
    {
        items.UpdateAsync(10, "New title", null, Arg.Any<DateTime>(), CancellationToken.None).Returns(affectedRows);

        var success = await service.UpdateAsync(10, "  New title  ", null, CancellationToken.None);

        Assert.AreEqual(expectedSuccess, success);
    }

    [TestMethod]
    public async Task DeleteAsync_DeletesConfirmationsBeforeTheItemAndCommits()
    {
        items.ExistsAsync(10, CancellationToken.None).Returns(true);

        var success = await service.DeleteAsync(10, CancellationToken.None);

        Assert.IsTrue(success);
        Received.InOrder(() =>
        {
            _ = items.RemoveItemConfirmationsAsync(10, CancellationToken.None);
            _ = items.RemoveAsync(10, CancellationToken.None);
            _ = transaction.CommitAsync(CancellationToken.None);
        });
    }
}
