using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.Interview;
using NexorHire.Enums;
using NexorHire.Interfaces;

namespace NexorHire.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class InterviewController(IInterviewService service) : ControllerBase
{
    /// <summary>Schedules an interview for a candidate.</summary>
    [HttpPost]
    [Authorize(Policy = nameof(UserRole.Employer))]
    [ProducesResponseType(typeof(InterviewResponseDTO), StatusCodes.Status201Created)]
    public async Task<IActionResult> Schedule(ScheduleInterviewDTO request, CancellationToken cancellationToken)
    {
        var result = await service.ScheduleAsync(UserId(), request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = result.InterviewId }, result);
    }

    /// <summary>Returns an interview visible to the authenticated participant.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(InterviewResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken) => (await service.GetAsync(UserId(), id, cancellationToken)) is { } result ? Ok(result) : NotFound();

    /// <summary>Lists interviews belonging to the authenticated candidate.</summary>
    [HttpGet("candidate/{candidateUserId:int}")]
    [Authorize(Policy = nameof(UserRole.Candidate))]
    [ProducesResponseType(typeof(IReadOnlyList<InterviewResponseDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCandidate(int candidateUserId, CancellationToken cancellationToken) => candidateUserId == UserId() ? Ok(await service.GetCandidateInterviewsAsync(candidateUserId, cancellationToken)) : Forbid();

    /// <summary>Updates employer-owned interview details.</summary>
    [HttpPut("{id:int}")]
    [Authorize(Policy = nameof(UserRole.Employer))]
    [ProducesResponseType(typeof(InterviewResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateInterviewDTO request, CancellationToken cancellationToken) => (await service.UpdateAsync(UserId(), id, request, cancellationToken)) is { } result ? Ok(result) : NotFound();

    /// <summary>Updates the status of an interview visible to the authenticated participant.</summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Status(int id, UpdateInterviewStatusDTO request, CancellationToken cancellationToken) => await service.UpdateStatusAsync(UserId(), id, request, cancellationToken) ? NoContent() : NotFound();

    /// <summary>Cancels an interview visible to the authenticated participant.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(int id, CancellationToken cancellationToken) => await service.CancelAsync(UserId(), id, cancellationToken) ? NoContent() : NotFound();

    private int UserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
