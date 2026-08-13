using HackerRank1.Application.Abstractions.Security;
using HackerRank1.Application.DTO;
using HackerRank1.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Api.Controllers;

public record TokenResponse(string token);

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IAuthenticationService authenticationService;
    private readonly ITokenGenerator tokenGenerator;

    public UsersController(IAuthenticationService authenticationService, ITokenGenerator tokenGenerator)
    {
        this.authenticationService = authenticationService;
        this.tokenGenerator = tokenGenerator;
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

        var token = tokenGenerator.GenerateToken(validUser);
        return Ok(new TokenResponse(token));
    }
}
