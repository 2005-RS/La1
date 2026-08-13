using HackerRank1.Domain.Models;

namespace HackerRank1.Application.Abstractions.Persistence;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<User> AddAsync(User user);
    Task<bool> EmailExistsAsync(string email);
}
