using Microsoft.AspNetCore.Mvc;
using WexaGraphApi.Models;
using WexaGraphApi.Services;

namespace WexaGraphApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuesController : ControllerBase
{
    private readonly CognoDbService _cognoDbService;

    public IssuesController(CognoDbService cognoDbService)
    {
        _cognoDbService = cognoDbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetIssues()
    {
        var issues =
            await _cognoDbService.GetIssuesAsync();

        return Ok(issues);
    }

    [HttpGet("{issueId}/candidates")]
    public async Task<IActionResult> GetCandidates(string issueId)
    {
        var candidates =
            await _cognoDbService.GetCandidatesForIssueAsync(issueId);

        return Ok(candidates);
    }
    [HttpGet("{issueId}")]
    public async Task<IActionResult> GetIssue(string issueId)
    {
        var issue = await _cognoDbService.GetIssueAsync(issueId);

        return Ok(issue);
    }


    [HttpPost]
    public async Task<IActionResult> CreateIssue(
    CreateIssueRequest request)
    {
        var issue = await _cognoDbService.CreateIssueAsync(request);

        return CreatedAtAction(
            nameof(GetIssue),
            new { issueId = issue.Id },
            issue);
    }


    [HttpPost("{issueId}/assign")]
    public async Task<IActionResult> AssignIssue(
    string issueId,
    AssignIssueRequest request)
    {
        var assignment =
            await _cognoDbService.AssignIssueAsync(
                issueId,
                request);

        return Ok(assignment);
    }

    [HttpPut("{issueId}/status")]
    public async Task<IActionResult> UpdateIssueStatus(
    string issueId,
    UpdateIssueStatusRequest request)
    {
        var result =
            await _cognoDbService.UpdateIssueStatusAsync(
                issueId,
                request);

        return Ok(result);
    }
    [HttpGet("{issueId}/status-history")]
    public async Task<IActionResult> GetIssueStatusHistory(
    string issueId)
    {
        var result =
            await _cognoDbService.GetIssueStatusHistoryAsync(
                issueId);

        return Ok(result);
    }
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetManagerDashboard()
    {
        var result =
            await _cognoDbService.GetManagerDashboardAsync();

        return Ok(result);
    }

    //[HttpGet("{issueId}/suitable-users")]
    //public async Task<IActionResult> FindSuitableUsers(
    //string issueId)
    //{
    //    var result =
    //        await _cognoDbService.FindSuitableUsersForIssueAsync(
    //            issueId);

    //    return Ok(result);
    //}
    [HttpGet("search")]
    public async Task<IActionResult> SearchIssues(
    [FromQuery] string? status,
    [FromQuery] string? priority,
    [FromQuery] bool? assigned,
    [FromQuery] string? search)
    {
        var result = await _cognoDbService.SearchIssuesAsync(
            status,
            priority,
            assigned,
            search);

        return Ok(result);
    }

    [HttpGet("issue/{issueId}")]
    public async Task<IActionResult> GetIssueDetails(string issueId)
    {
        var issue = await _cognoDbService.GetIssueDetailsAsync(issueId);

        if (issue == null)
            return NotFound(new { message = "Issue not found" });

        return Ok(issue);
    }
    [HttpGet("{issueId}/suitable-users")]
    public async Task<IActionResult> GetSuitableUsers(
    string issueId)
    {
        var users =
            await _cognoDbService.GetSuitableUsersAsync(issueId);

        return Ok(users);
    }
}