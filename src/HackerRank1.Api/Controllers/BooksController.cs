using HackerRank1.Application.DTO;
using HackerRank1.Application.Services;
using HackerRank1.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Api.Controllers;

[ApiController]
[Route("api/libraries/{libraryId}/[controller]")]
[Authorize]
public class BooksController : ControllerBase
{
    private readonly ILibrariesService librariesService;
    private readonly IBooksService booksService;

    public BooksController(IBooksService booksService, ILibrariesService librariesService)
    {
        this.librariesService = librariesService;
        this.booksService = booksService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int libraryId)
    {
        var library = (await librariesService.Get(new[] { libraryId })).FirstOrDefault();
        if (library is null)
        {
            return NotFound();
        }

        var books = await booksService.Get(libraryId, null);
        return Ok(books.Select(ToDto));
    }

    [HttpPost]
    public async Task<IActionResult> Add(int libraryId, CreateBookRequest bookRequest)
    {
        var library = (await librariesService.Get(new[] { libraryId })).FirstOrDefault();
        if (library is null)
        {
            return NotFound();
        }

        var book = new Book
        {
            Name = bookRequest.Name,
            Category = bookRequest.Category,
            LibraryId = libraryId
        };

        var createdBook = await booksService.Add(book);
        return Created($"/api/libraries/{libraryId}/books/{createdBook.Id}", ToDto(createdBook));
    }

    private static BookDto ToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Name = book.Name,
            Category = book.Category,
            LibraryId = book.LibraryId
        };
    }
}
