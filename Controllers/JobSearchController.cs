using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NexorHire.DTOs.JobSearch;
using NexorHire.Enums;
using NexorHire.Interfaces;

namespace NexorHire.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = nameof(UserRole.Candidate))]
public sealed class JobSearchController(IJobSearchService service) : ControllerBase
{
    /// <summary>Searches open jobs using candidate-safe filters, pagination, and sorting.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedJobSearchResultDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Search([FromQuery] JobFilterDTO filter, CancellationToken cancellationToken) => Ok(await service.SearchAsync(filter, cancellationToken));

    /// <summary>Returns an open job listing by identifier.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(JobSearchResultDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Get(int id, CancellationToken cancellationToken) => (await service.GetAsync(id, cancellationToken)) is { } result ? Ok(result) : NotFound();
}
