namespace WexaGraphApi.Models;

public class UserSkill
{
    public string SkillId { get; set; } = string.Empty;

    public string SkillName { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public int ExperienceYears { get; set; }
}