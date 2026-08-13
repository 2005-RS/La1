using HackerRank1.Entities.Models;

namespace HackerRank1.DataAccess.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<User> AddAsync(User user);
    Task<bool> EmailExistsAsync(string email);
}