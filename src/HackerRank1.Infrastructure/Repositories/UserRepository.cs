using HackerRank1.Application.Abstractions.Persistence;
using HackerRank1.Domain.Models;
using HackerRank1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly LibraryContext libraryContext;

    public UserRepository(LibraryContext libraryContext)
    {
        this.libraryContext = libraryContext;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await libraryContext.Users.SingleOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await libraryContext.Users.SingleOrDefaultAsync(u => u.Id == id);
    }

    public async Task<User> AddAsync(User user)
    {
        await libraryContext.Users.AddAsync(user);
        await libraryContext.SaveChangesAsync();
        return user;
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await libraryContext.Users.AnyAsync(u => u.Email == email);
    }
}
