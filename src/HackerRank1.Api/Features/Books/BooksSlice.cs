using HackerRank1.Api.Features.Libraries;
using HackerRank1.Api.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HackerRank1.Api.Features.Books;

public class Book
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public int LibraryId { get; set; }

    public virtual Library? Library { get; set; }
}

public class CreateBookRequest
{
    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;
}

public class BookDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public int LibraryId { get; set; }
}

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAsync(int libraryId, int[]? ids);
    Task<Book> AddAsync(Book book);
}

public class BookRepository : IBookRepository
{
    private readonly LibraryContext libraryContext;

    public BookRepository(LibraryContext libraryContext)
    {
        this.libraryContext = libraryContext;
    }

    public async Task<IEnumerable<Book>> GetAsync(int libraryId, int[]? ids)
    {
        var query = libraryContext.Books.AsQueryable().Where(book => book.LibraryId == libraryId);

        if (ids != null && ids.Any())
        {
            query = query.Where(book => ids.Contains(book.Id));
        }

        return await query.ToListAsync();
    }

    public async Task<Book> AddAsync(Book book)
    {
        await libraryContext.Books.AddAsync(book);
        await libraryContext.SaveChangesAsync();
        return book;
    }
}

public interface IBooksService
{
    Task<IEnumerable<Book>> GetAsync(int libraryId, int[]? ids);
    Task<Book> AddAsync(Book book);
}

public class BooksService : IBooksService
{
    private readonly IBookRepository bookRepository;

    public BooksService(IBookRepository bookRepository)
    {
        this.bookRepository = bookRepository;
    }

    public Task<IEnumerable<Book>> GetAsync(int libraryId, int[]? ids)
    {
        return bookRepository.GetAsync(libraryId, ids);
    }

    public Task<Book> AddAsync(Book book)
    {
        return bookRepository.AddAsync(book);
    }
}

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
        var library = (await librariesService.GetAsync(new[] { libraryId })).FirstOrDefault();
        if (library is null)
        {
            return NotFound();
        }

        var books = await booksService.GetAsync(libraryId, null);
        return Ok(books.Select(ToDto));
    }

    [HttpPost]
    public async Task<IActionResult> Add(int libraryId, CreateBookRequest bookRequest)
    {
        var library = (await librariesService.GetAsync(new[] { libraryId })).FirstOrDefault();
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

        var createdBook = await booksService.AddAsync(book);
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
