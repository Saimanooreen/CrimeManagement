using System;
using System.ComponentModel.DataAnnotations;

namespace CrimeManagement.Application.DTOs.Auth;

public class RegisterUserDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    [Required]
    public DateTime DateOfBirth { get; set; }

    [Required]
    public string AadhaarNumber { get; set; } = string.Empty;

    [Required]
    public string PanNumber { get; set; } = string.Empty;
}