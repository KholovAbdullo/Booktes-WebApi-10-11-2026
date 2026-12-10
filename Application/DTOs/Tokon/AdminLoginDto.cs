using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.Admin;

public class AdminLoginDto
{
    public string UserName { get; set; }=string.Empty;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    [Required]
    public string Password { get; set; } = string.Empty;
}