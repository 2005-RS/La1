using HackerRank1.Domain.Models;

namespace HackerRank1.Application.Abstractions.Persistence;

public interface IBookRepository
{
    Task<IEnumerable<Book>> Get(int libraryId, int[]? ids);
    Task<Book> Add(Book book);
    Task<Book> Update(Book book);
    Task<bool> Delete(Book book);
}
