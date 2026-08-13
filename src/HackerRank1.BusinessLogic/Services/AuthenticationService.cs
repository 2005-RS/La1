using HackerRank1.BusinessLogic.Helpers;
using HackerRank1.DataAccess.Repositories;
using HackerRank1.Entities.Models;

namespace HackerRank1.BusinessLogic.Services;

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