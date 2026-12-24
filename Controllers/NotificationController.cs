using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.Notification;
using NexorHire.Interfaces;

namespace NexorHire.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class NotificationController(INotificationService service) : ControllerBase
{
    /// <summary>Lists notifications owned by the authenticated user.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<NotificationResponseDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) => Ok(await service.GetAllAsync(UserId(), cancellationToken));

    /// <summary>Returns one notification owned by the authenticated user.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(NotificationResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken) => (await service.GetAsync(UserId(), id, cancellationToken)) is { } result ? Ok(result) : NotFound();

    /// <summary>Marks one owned notification as read.</summary>
    [HttpPatch("{id:int}/read")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> MarkRead(int id, CancellationToken cancellationToken) => await service.MarkReadAsync(UserId(), id, cancellationToken) ? NoContent() : NotFound();

    /// <summary>Marks all notifications owned by the authenticated user as read.</summary>
    [HttpPatch("read-all")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> MarkAllRead(CancellationToken cancellationToken) => Ok(new { updated = await service.MarkAllReadAsync(UserId(), cancellationToken) });

    /// <summary>Deletes one notification owned by the authenticated user.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken) => await service.DeleteAsync(UserId(), id, cancellationToken) ? NoContent() : NotFound();

    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
