namespace WexaGraphApi.Models;

public class Candidate
{
    public string UserId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Skill { get; set; } = string.Empty;

    public int Experience { get; set; }
}