using HackerRank1.Api.Infrastructure.Auth;
using HackerRank1.Api.Infrastructure.Configuration;
using HackerRank1.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HackerRank1.Api.Features.Users;

public class User
{
    [Key]
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string PasswordSalt { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}

public record TokenResponse(string token);

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User> AddAsync(User user);
    Task<bool> EmailExistsAsync(string email);
}

public class UserRepository : IUserRepository
{
    private readonly LibraryContext libraryContext;

    public UserRepository(LibraryContext libraryContext)
    {
        this.libraryContext = libraryContext;
    }

    public Task<User?> GetByEmailAsync(string email)
    {
        return libraryContext.Users.SingleOrDefaultAsync(user => user.Email == email);
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return libraryContext.Users.AnyAsync(user => user.Email == email);
    }

    public async Task<User> AddAsync(User user)
    {
        await libraryContext.Users.AddAsync(user);
        await libraryContext.SaveChangesAsync();
        return user;
    }
}

public interface IAuthenticationService
{
    Task<User?> RegisterAsync(string email, string password, string role);
    Task<User?> AuthenticateAsync(string email, string password);
}

public class AuthenticationService : IAuthenticationService
{
    private readonly IUserRepository userRepository;
    private readonly PasswordHasher passwordHasher;

    public AuthenticationService(IUserRepository userRepository, PasswordHasher passwordHasher)
    {
        this.userRepository = userRepository;
        this.passwordHasher = passwordHasher;
    }

    public async Task<User?> RegisterAsync(string email, string password, string role)
    {
        if (await userRepository.EmailExistsAsync(email))
        {
            return null;
        }

        var passwordHash = passwordHasher.Hash(password, out var salt);
        var user = new User
        {
            Email = email,
            PasswordHash = passwordHash,
            PasswordSalt = salt,
            Role = role
        };

        return await userRepository.AddAsync(user);
    }

    public async Task<User?> AuthenticateAsync(string email, string password)
    {
        var user = await userRepository.GetByEmailAsync(email);
        if (user is null || !passwordHasher.Verify(password, user.PasswordHash, user.PasswordSalt))
        {
            return null;
        }

        return user;
    }
}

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
