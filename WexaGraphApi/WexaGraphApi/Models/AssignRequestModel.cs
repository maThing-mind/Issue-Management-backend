using System.ComponentModel.DataAnnotations;

namespace WexaGraphApi.Models;

public class AssignIssueRequest
{
    [Required]
    public string UserId { get; set; } = string.Empty;
}