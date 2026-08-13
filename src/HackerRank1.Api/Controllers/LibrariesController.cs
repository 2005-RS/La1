using HackerRank1.BusinessLogic.Services;
using HackerRank1.Entities.DTO;
using HackerRank1.Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Api.Controllers;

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
        var libraries = await librariesService.Get(null);
        return Ok(libraries.Select(ToDto));
    }

    [HttpGet("{libraryId}")]
    public async Task<IActionResult> Get(int libraryId)
    {
        var library = (await librariesService.Get(new[] { libraryId })).FirstOrDefault();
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

        var createdLibrary = await librariesService.Add(library);
        return CreatedAtAction(nameof(Get), new { libraryId = createdLibrary.Id }, ToDto(createdLibrary));
    }

    [HttpPut("{libraryId}")]
    public async Task<IActionResult> Update(int libraryId, CreateLibraryRequest libraryRequest)
    {
        var existingLibrary = (await librariesService.Get(new[] { libraryId })).FirstOrDefault();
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

        await librariesService.Update(library);
        return NoContent();
    }

    [HttpDelete("{libraryId}")]
    public async Task<IActionResult> Delete(int libraryId)
    {
        var existingLibrary = (await librariesService.Get(new[] { libraryId })).FirstOrDefault();
        if (existingLibrary is null)
        {
            return NotFound();
        }

        await librariesService.Delete(existingLibrary);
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