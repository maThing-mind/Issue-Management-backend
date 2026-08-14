namespace WexaGraphApi.Models;

public class IssueAssignment
{
    public string IssueId { get; set; } = string.Empty;

    public string IssueTitle { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public string UserName { get; set; } = string.Empty;

    public string SkillName { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }
}