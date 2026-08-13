using HackerRank1.Application.Abstractions.Persistence;
using HackerRank1.Domain.Models;
using HackerRank1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Infrastructure.Repositories;

public class LibraryRepository : ILibraryRepository
{
    private readonly LibraryContext libraryContext;

    public LibraryRepository(LibraryContext libraryContext)
    {
        this.libraryContext = libraryContext;
    }

    public async Task<IEnumerable<Library>> Get(int[]? ids)
    {
        var libraries = libraryContext.Libraries.AsQueryable();

        if (ids != null && ids.Any())
        {
            libraries = libraries.Where(x => ids.Contains(x.Id));
        }

        return await libraries.ToListAsync();
    }

    public async Task<Library> Add(Library library)
    {
        await libraryContext.Libraries.AddAsync(library);
        await libraryContext.SaveChangesAsync();
        return library;
    }

    public async Task<IEnumerable<Library>> AddRange(IEnumerable<Library> libraries)
    {
        await libraryContext.Libraries.AddRangeAsync(libraries);
        await libraryContext.SaveChangesAsync();
        return libraries;
    }

    public async Task<Library> Update(Library library)
    {
        var libraryForChanges = await libraryContext.Libraries.SingleAsync(x => x.Id == library.Id);
        libraryForChanges.Name = library.Name;
        libraryForChanges.Location = library.Location;

        libraryContext.Libraries.Update(libraryForChanges);
        await libraryContext.SaveChangesAsync();
        return libraryForChanges;
    }

    public async Task<bool> Delete(Library library)
    {
        libraryContext.Libraries.Remove(library);
        await libraryContext.SaveChangesAsync();
        return true;
    }
}
