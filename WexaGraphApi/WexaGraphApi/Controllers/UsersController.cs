using Microsoft.AspNetCore.Mvc;
using WexaGraphApi.Models;
using WexaGraphApi.Services;

namespace WexaGraphApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly CognoDbService _cognoDbService;

    public UsersController(CognoDbService cognoDbService)
    {
        _cognoDbService = cognoDbService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _cognoDbService.GetUsersAsync();

        return Ok(users);
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUser(string userId)
    {
        var user = await _cognoDbService.GetUserAsync(userId);

        return Ok(user);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(
    CreateUserRequest request)
    {
        var user = await _cognoDbService.CreateUserAsync(request);

        return CreatedAtAction(
            nameof(GetUser),
            new { userId = user.Id },
            user);
    }

    [HttpGet("{userId}/skills")]
    public async Task<IActionResult> GetUserSkills(string userId)
    {
        var skills =
            await _cognoDbService.GetUserSkillsAsync(userId);

        return Ok(skills);
    }

    [HttpPut("{userId}")]
    public async Task<IActionResult> UpdateUser(
    string userId,
    UpdateUserRequest request)
    {
        var user = await _cognoDbService.UpdateUserAsync(
            userId,
            request);

        return Ok(user);
    }

    [HttpPost("{userId}/skills")]
    public async Task<IActionResult> AddUserSkill(
    string userId,
    AddUserSkillRequest request)
    {
        var skill = await _cognoDbService.AddUserSkillAsync(
            userId,
            request);

        return Ok(skill);
    }

    [HttpPut("{userId}/skills/{skillId}")]
    public async Task<IActionResult> UpdateUserSkill(
    string userId,
    string skillId,
    UpdateUserSkillRequest request)
    {
        var skill = await _cognoDbService.UpdateUserSkillAsync(
            userId,
            skillId,
            request);

        return Ok(skill);
    }
    [HttpDelete("{userId}/skills/{skillId}")]
    public async Task<IActionResult> RemoveUserSkill(
    string userId,
    string skillId)
    {
        await _cognoDbService.RemoveUserSkillAsync(
            userId,
            skillId);

        return NoContent();
    }


    [HttpGet("{managerId}/team")]
    public async Task<IActionResult> GetManagedTeam(
    string managerId)
    {
        var team = await _cognoDbService.GetManagedTeamAsync(
            managerId);

        return Ok(team);
    }
}