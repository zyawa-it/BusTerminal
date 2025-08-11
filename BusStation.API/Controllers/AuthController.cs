using BusStation.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

namespace BusStation.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{


    [HttpPost("login")]
    public IActionResult Login(LoginDto loginDto)
    {
        //TODO: Заменить на реальную проверку пользователя
        if (loginDto.Email == "admin" && loginDto.Password == "admin")
        {
            return Ok(new { Message = "Login successful!" });
        }

        return Unauthorized("Invalid credentials");
    }
}