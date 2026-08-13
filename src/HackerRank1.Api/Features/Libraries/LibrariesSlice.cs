using HackerRank1.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HackerRank1.Api.Features.Libraries;

public class Library
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;
}

public class CreateLibraryRequest
{
    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;
}

public class LibraryDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;
}

public interface ILibraryRepository
{
    Task<IEnumerable<Library>> GetAsync(int[]? ids);
    Task<Library> AddAsync(Library library);
    Task<Library> UpdateAsync(Library library);
    Task<bool> DeleteAsync(Library library);
}

public class LibraryRepository : ILibraryRepository
{
    private readonly LibraryContext libraryContext;

    public LibraryRepository(LibraryContext libraryContext)
    {
        this.libraryContext = libraryContext;
    }

    public async Task<IEnumerable<Library>> GetAsync(int[]? ids)
    {
        var libraries = libraryContext.Libraries.AsQueryable();

        if (ids != null && ids.Any())
        {
            libraries = libraries.Where(library => ids.Contains(library.Id));
        }

        return await libraries.ToListAsync();
    }

    public async Task<Library> AddAsync(Library library)
    {
        await libraryContext.Libraries.AddAsync(library);
        await libraryContext.SaveChangesAsync();
        return library;
    }

    public async Task<Library> UpdateAsync(Library library)
    {
        var libraryForChanges = await libraryContext.Libraries.SingleAsync(item => item.Id == library.Id);
        libraryForChanges.Name = library.Name;
        libraryForChanges.Location = library.Location;

        libraryContext.Libraries.Update(libraryForChanges);
        await libraryContext.SaveChangesAsync();
        return libraryForChanges;
    }

    public async Task<bool> DeleteAsync(Library library)
    {
        libraryContext.Libraries.Remove(library);
        await libraryContext.SaveChangesAsync();
        return true;
    }
}

public interface ILibrariesService
{
    Task<IEnumerable<Library>> GetAsync(int[]? ids);
    Task<Library> AddAsync(Library library);
    Task<Library> UpdateAsync(Library library);
    Task<bool> DeleteAsync(Library library);
}

public class LibrariesService : ILibrariesService
{
    private readonly ILibraryRepository libraryRepository;

    public LibrariesService(ILibraryRepository libraryRepository)
    {
        this.libraryRepository = libraryRepository;
    }

    public Task<IEnumerable<Library>> GetAsync(int[]? ids)
    {
        return libraryRepository.GetAsync(ids);
    }

    public Task<Library> AddAsync(Library library)
    {
        return libraryRepository.AddAsync(library);
    }

    public Task<Library> UpdateAsync(Library library)
    {
        return libraryRepository.UpdateAsync(library);
    }

    public Task<bool> DeleteAsync(Library library)
    {
        return libraryRepository.DeleteAsync(library);
    }
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LibrariesController : ControllerBase
{
    private readonly ILibrariesService librariesService;

    public LibrariesController(ILibrariesService librariesService)
    {
        this.librariesService = librariesService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var libraries = await librariesService.GetAsync(null);
        return Ok(libraries.Select(ToDto));
    }

    [HttpGet("{libraryId}")]
    public async Task<IActionResult> Get(int libraryId)
    {
        var library = (await librariesService.GetAsync(new[] { libraryId })).FirstOrDefault();
        if (library is null)
        {
            return NotFound();
        }

        return Ok(ToDto(library));
    }

    [HttpPost]
    public async Task<IActionResult> Add(CreateLibraryRequest libraryRequest)
    {
        var library = new Library
        {
            Name = libraryRequest.Name,
            Location = libraryRequest.Location
        };

        var createdLibrary = await librariesService.AddAsync(library);
        return CreatedAtAction(nameof(Get), new { libraryId = createdLibrary.Id }, ToDto(createdLibrary));
    }

    [HttpPut("{libraryId}")]
    public async Task<IActionResult> Update(int libraryId, CreateLibraryRequest libraryRequest)
    {
        var existingLibrary = (await librariesService.GetAsync(new[] { libraryId })).FirstOrDefault();
        if (existingLibrary is null)
        {
            return NotFound();
        }

        var library = new Library
        {
            Id = libraryId,
            Name = libraryRequest.Name,
            Location = libraryRequest.Location
        };

        await librariesService.UpdateAsync(library);
        return NoContent();
    }

    [HttpDelete("{libraryId}")]
    public async Task<IActionResult> Delete(int libraryId)
    {
        var existingLibrary = (await librariesService.GetAsync(new[] { libraryId })).FirstOrDefault();
        if (existingLibrary is null)
        {
            return NotFound();
        }

        await librariesService.DeleteAsync(existingLibrary);
        return NoContent();
    }

    private static LibraryDto ToDto(Library library)
    {
        return new LibraryDto
        {
            Id = library.Id,
            Name = library.Name,
            Location = library.Location
        };
    }
}
