namespace BusStation.Shared.DTOs.Auth;

public record AuthResponseDto(
    string Token,
    DateTime Expiration);