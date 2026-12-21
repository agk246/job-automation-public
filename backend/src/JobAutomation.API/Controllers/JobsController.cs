using JobAutomation.Application.Common.Interfaces;
using JobAutomation.Application.Jobs.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace JobAutomation.API.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class JobsController(ISender mediator, IAutomationService automation) : ControllerBase
{
  private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

  // GET /api/jobs/search
  [HttpGet("search")]
  public async Task<IActionResult> Search(
      [FromQuery] string keywords = "",
      [FromQuery] string? location = null,
      [FromQuery] bool remote = false,
      [FromQuery] int maxApplications = 25,
      [FromQuery] string? experienceLevel = null,
      [FromQuery] string? datePosted = null,
      [FromQuery] string? blacklist = null,
      [FromQuery] bool localOnly = false,
      [FromQuery] bool easyApplyOnly = false,
      CancellationToken ct = default)
  {
    var result = await mediator.Send(
        new SearchJobsQuery(keywords, location, remote, maxApplications,
            experienceLevel, datePosted, blacklist, UserId, localOnly, easyApplyOnly), ct);

    return Ok(new { jobs = result.Jobs, sessionExpired = result.SessionExpired });
  }

  // POST /api/jobs/open  — opens the job URL inside the user's stored LinkedIn session browser
  [HttpPost("open")]
  public IActionResult OpenInBrowser([FromBody] OpenJobRequest req)
  {
    if (string.IsNullOrWhiteSpace(req.Url))
      return BadRequest("url is required");

    automation.OpenJobInBrowserAsync(req.Url, UserId);
    return Ok();
  }
}

public record OpenJobRequest(string Url);
