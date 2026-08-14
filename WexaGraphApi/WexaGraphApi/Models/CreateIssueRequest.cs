using System.ComponentModel.DataAnnotations;

namespace WexaGraphApi.Models;

public class CreateIssueRequest
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Required]
    [MinLength(3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(5)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Priority { get; set; } = string.Empty;

    [Required]
    public string SkillId { get; set; } = string.Empty;
}