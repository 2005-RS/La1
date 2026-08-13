using HackerRank1.Entities.Models;

namespace HackerRank1.DataAccess.Repositories;

public interface ILibraryRepository
{
    Task<IEnumerable<Library>> Get(int[]? ids);
    Task<Library> Add(Library library);
    Task<IEnumerable<Library>> AddRange(IEnumerable<Library> libraries);
    Task<Library> Update(Library library);
    Task<bool> Delete(Library library);
}