namespace BusStation.Shared.DTOs.Auth;

public sealed record AuthResponseDto(
    string Token,
    DateTime Expiration);