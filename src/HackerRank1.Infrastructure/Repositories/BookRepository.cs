using HackerRank1.Application.Abstractions.Persistence;
using HackerRank1.Domain.Models;
using HackerRank1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryContext libraryContext;

    public BookRepository(LibraryContext libraryContext)
    {
        this.libraryContext = libraryContext;
    }

    public async Task<IEnumerable<Book>> Get(int libraryId, int[]? ids)
    {
        var query = libraryContext.Books.AsQueryable().Where(b => b.LibraryId == libraryId);

        if (ids != null && ids.Any())
        {
            query = query.Where(b => ids.Contains(b.Id));
        }

        return await query.ToListAsync();
    }

    public async Task<Book> Add(Book book)
    {
        await libraryContext.Books.AddAsync(book);
        await libraryContext.SaveChangesAsync();
        return book;
    }

    public async Task<Book> Update(Book book)
    {
        var existingBook = await libraryContext.Books.SingleAsync(x => x.Id == book.Id);
        existingBook.Name = book.Name;
        existingBook.Category = book.Category;
        existingBook.LibraryId = book.LibraryId;

        libraryContext.Books.Update(existingBook);
        await libraryContext.SaveChangesAsync();
        return existingBook;
    }

    public async Task<bool> Delete(Book book)
    {
        libraryContext.Books.Remove(book);
        await libraryContext.SaveChangesAsync();
        return true;
    }
}
