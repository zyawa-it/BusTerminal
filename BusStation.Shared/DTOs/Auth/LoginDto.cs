using System.ComponentModel.DataAnnotations;

namespace BusStation.Shared.DTOs.Auth;

public sealed record LoginDto(
    [Required, EmailAddress] string Email,
    [Required] string Password);