using HackerRank1.Application.Abstractions.Persistence;
using HackerRank1.Domain.Models;

namespace HackerRank1.Application.Services
{
    public class LibrariesService : ILibrariesService
    {
        private readonly ILibraryRepository libraryRepository;

        public LibrariesService(ILibraryRepository libraryRepository)
        {
            this.libraryRepository = libraryRepository;
        }

        public async Task<IEnumerable<Library>> Get(int[]? ids)
        {
            return await libraryRepository.Get(ids);
        }

        public async Task<Library> Add(Library library)
        {
            return await libraryRepository.Add(library);
        }

        public async Task<IEnumerable<Library>> AddRange(IEnumerable<Library> libraries)
        {
            return await libraryRepository.AddRange(libraries);
        }

        public async Task<Library> Update(Library library)
        {
            return await libraryRepository.Update(library);
        }

        public async Task<bool> Delete(Library library)
        {
            return await libraryRepository.Delete(library);
        }
    }

    public interface ILibrariesService
    {
        Task<IEnumerable<Library>> Get(int[]? ids);

        Task<Library> Add(Library library);

        Task<IEnumerable<Library>> AddRange(IEnumerable<Library> libraries);

        Task<Library> Update(Library library);

        Task<bool> Delete(Library library);
    }
}
