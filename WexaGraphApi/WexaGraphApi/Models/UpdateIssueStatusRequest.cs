using System.ComponentModel.DataAnnotations;

namespace WexaGraphApi.Models;

public class UpdateIssueStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;

    [Required]
    public string ChangedByUserId { get; set; } = string.Empty;
}