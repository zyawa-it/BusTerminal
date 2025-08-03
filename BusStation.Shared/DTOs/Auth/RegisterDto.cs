using System.ComponentModel.DataAnnotations;

namespace BusStation.Shared.DTOs.Auth;

public sealed record RegisterDto
{


    [Required, EmailAddress] 
    public string Email { get; init; }
    
    [Required, MinLength(8)]
    public string Password { get; init; }

    [Required, Compare(nameof(Password))]
    public string ConfirmPassword { get; init; }

    public RegisterDto(string email, string password, string confirmPassword)
    {
        Email = email;
        Password = password;
        ConfirmPassword = confirmPassword;
    }
}