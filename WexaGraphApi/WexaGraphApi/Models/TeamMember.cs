namespace WexaGraphApi.Models;

public class TeamMember
{
    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public List<UserSkill> Skills { get; set; } = new();
}