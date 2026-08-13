using HackerRank1.BusinessLogic.Helpers;
using HackerRank1.BusinessLogic.Services;
using HackerRank1.Entities.DTO;
using HackerRank1.Entities.Settings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Api.Controllers;

public record TokenResponse(string token);

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IAuthenticationService authenticationService;
    private readonly JwtSettings jwtSettings;

    public UsersController(IAuthenticationService authenticationService, JwtSettings jwtSettings)
    {
        this.authenticationService = authenticationService;
        this.jwtSettings = jwtSettings;
    }

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterRequest registerRequest)
    {
        if (string.IsNullOrWhiteSpace(registerRequest.Email) ||
            string.IsNullOrWhiteSpace(registerRequest.Password) ||
            registerRequest.Password.Length < 8)
        {
            return BadRequest();
        }

        var user = await authenticationService.RegisterAsync(registerRequest.Email, registerRequest.Password, "user");
        if (user is null)
        {
            return Conflict();
        }

        return Created($"/api/users/{user.Id}", new { user.Id, user.Email, user.Role });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest loginRequest)
    {
        var validUser = await authenticationService.AuthenticateAsync(loginRequest.Email, loginRequest.Password);
        if (validUser is null)
        {
            return Unauthorized();
        }

        var token = TokenGenerator.GenerateToken(validUser, jwtSettings);
        return Ok(new TokenResponse(token));
    }
}