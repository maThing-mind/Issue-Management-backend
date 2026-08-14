using System.ComponentModel.DataAnnotations;

namespace WexaGraphApi.Models;

public class AddUserSkillRequest
{
    [Required]
    public string SkillId { get; set; } = string.Empty;

    [Range(0, 50)]
    public int ExperienceYears { get; set; }
}