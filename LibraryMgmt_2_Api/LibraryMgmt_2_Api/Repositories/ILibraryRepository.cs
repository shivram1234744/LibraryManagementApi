using LibraryMgmt_2_Api.Dtos;

namespace LibraryMgmt_2_Api.Repositories
{
    public interface ILibraryRepository
    {
        //Task<IEnumerable<LibraryDto>> GetAllLibraries();
        //Task<LibraryDto?> GetLibraryById(int id);

        Task<IEnumerable<LibraryDto>> GetAllLibraries();
        Task<LibraryDto?> GetLibraryById(int id);
        Task<LibraryDto> CreateLibrary(string libraryName); // Only name required
        Task<bool> UpdateLibrary(int id, LibraryDto libraryDto);
        Task<bool> DeleteLibrary(int id);
    }
}
