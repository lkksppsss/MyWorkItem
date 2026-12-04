using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyWorkItemApi.Models.Dtos;
using MyWorkItemApi.Models.ViewModels;
using MyWorkItemApi.Services;

namespace MyWorkItemApi.Controllers;

[ApiController]
[Authorize]
[Route("api")]
public sealed class WorkItemsController(WorkItemService workItems) : ControllerBase
{
    internal const string ManagementPolicy = "ManageWorkItems";

    [HttpGet("work-items")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType<List<WorkItemListItemViewModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> List([FromQuery] bool oldestFirst, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await workItems.ListAsync(userId, oldestFirst, cancellationToken);

        return Ok(result);
    }

    [HttpGet("work-items/{id:long}")]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    [ProducesResponseType<WorkItemDetailViewModel>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(long id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var item = await workItems.GetAsync(id, userId, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost("work-items/confirmations")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ConfirmBatch(ConfirmWorkItemsRequest request, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        if (request.WorkItemIds.Any(id => id <= 0))
        {
            ModelState.AddModelError(nameof(request.WorkItemIds), "Work item IDs must be positive.");
            return ValidationProblem(ModelState);
        }

        var result = await workItems.ConfirmBatchAsync(userId, request.WorkItemIds, cancellationToken);

        return result ? NoContent() : Problem(title: "A requested work item was not found", statusCode: StatusCodes.Status404NotFound);
    }

    [HttpDelete("work-items/{id:long}/confirmation")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RevokeConfirmation(long id, CancellationToken cancellationToken)
    {
        if (!TryGetUserId(out var userId))
        {
            return Unauthorized();
        }

        var result = await workItems.RevokeConfirmationAsync(id, userId, cancellationToken);

        return result ? NoContent() : NotFound();
    }

    [Authorize(Policy = ManagementPolicy)]
    [HttpPost("admin/work-items")]
    [ProducesResponseType<WorkItemDetailViewModel>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Create(SaveWorkItemRequest request, CancellationToken cancellationToken)
    {
        var item = await workItems.CreateAsync(request.Title, request.Description, cancellationToken);
        var result = CreatedAtAction(nameof(GetById), new { id = item.Id }, item);

        return result;
    }

    [Authorize(Policy = ManagementPolicy)]
    [HttpPut("admin/work-items/{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(long id, SaveWorkItemRequest request, CancellationToken cancellationToken)
    {
        var result = await workItems.UpdateAsync(id, request.Title, request.Description, cancellationToken);
        return result ? NoContent() : NotFound();
    }


    [Authorize(Policy = ManagementPolicy)]
    [HttpDelete("admin/work-items/{id:long}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(long id, CancellationToken cancellationToken)
    {
        var result = await workItems.DeleteAsync(id, cancellationToken);
        return result ? NoContent() : NotFound();
    }

    private bool TryGetUserId(out long userId) =>
        long.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out userId);
}
