using HackerRank1.Application.Abstractions.Persistence;
using HackerRank1.Domain.Models;

namespace HackerRank1.Application.Services
{
    public class BooksService : IBooksService
    {
        private readonly IBookRepository bookRepository;

        public BooksService(IBookRepository bookRepository)
        {
            this.bookRepository = bookRepository;
        }

        public async Task<IEnumerable<Book>> Get(int libraryId, int[]? ids)
        {
            return await bookRepository.Get(libraryId, ids);
        }

        public async Task<Book> Add(Book book)
        {
            return await bookRepository.Add(book);
        }

        public async Task<Book> Update(Book book)
        {
            return await bookRepository.Update(book);
        }

        public async Task<bool> Delete(Book book)
        {
            return await bookRepository.Delete(book);
        }
    }

    public interface IBooksService
    {
        Task<IEnumerable<Book>> Get(int libraryId, int[]? ids);

        Task<Book> Add(Book book);

        Task<Book> Update(Book book);

        Task<bool> Delete(Book book);
    }
}
