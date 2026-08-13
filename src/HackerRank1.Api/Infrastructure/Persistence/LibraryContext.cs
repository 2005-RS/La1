using HackerRank1.Api.Features.Books;
using HackerRank1.Api.Features.Libraries;
using HackerRank1.Api.Features.Users;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Api.Infrastructure.Persistence;

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> options)
        : base(options)
    {
    }

    public DbSet<Library> Libraries => Set<Library>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<User> Users => Set<User>();
}
