using System.ComponentModel.DataAnnotations;

namespace WexaGraphApi.Models;

public class UpdateUserSkillRequest
{
    [Range(0, 50)]
    public int ExperienceYears { get; set; }
}