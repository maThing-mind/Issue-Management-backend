using System.ComponentModel.DataAnnotations;

namespace WexaGraphApi.Models;

public class CreateUserRequest
{
    [Required]
    public string Id { get; set; } = string.Empty;

    [Required]
    [MinLength(2)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Status { get; set; } = "Available";
}