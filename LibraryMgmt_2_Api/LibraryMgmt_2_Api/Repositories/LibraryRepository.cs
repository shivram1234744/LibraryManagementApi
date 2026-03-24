using Dapper;
using LibraryMgmt_2_Api.Data;
using LibraryMgmt_2_Api.Dtos;
using MySql.Data.MySqlClient;

namespace LibraryMgmt_2_Api.Repositories
{
    public class LibraryRepository:ILibraryRepository
    {
        private readonly DapperContext _context;

        public LibraryRepository(DapperContext context)
        {
            _context = context;
        }
        //public async Task<IEnumerable<LibraryDto>> GetAllLibraries()
        //{
        //    using var connection = _context.CreateConnection();

        //    string query = "SELECT LibraryID,Name, CreatedDate,  Status FROM LibrariesMst WHERE Status = 1 OR Status IS NULL";

        //    return await connection.QueryAsync<LibraryDto>(query);
        //}

        //public async Task<LibraryDto?> GetLibraryById(int id)
        //{
        //    using var connection = _context.CreateConnection();

        //    string query = "SELECT LibraryID,Name, CreatedDate, Status  FROM LibrariesMst WHERE LibraryID = @Id";

        //    return await connection.QueryFirstOrDefaultAsync<LibraryDto>(query, new { Id = id });
        //}

        public async Task<IEnumerable<LibraryDto>> GetAllLibraries()
        {
            using var connection = _context.CreateConnection();
            string query = "SELECT LibraryID, Name, CreatedDate, Status FROM LibrariesMst WHERE Status = 1 OR Status IS NULL";
            return await connection.QueryAsync<LibraryDto>(query);
        }

        public async Task<LibraryDto?> GetLibraryById(int id)
        {
            using var connection = _context.CreateConnection();
            string query = "SELECT LibraryID, Name, CreatedDate, Status FROM LibrariesMst WHERE LibraryID = @Id";
            return await connection.QueryFirstOrDefaultAsync<LibraryDto>(query, new { Id = id });
        }

        public async Task<LibraryDto> CreateLibrary(string libraryName)
        {
            using var connection = _context.CreateConnection();

            string query = @"
        INSERT INTO LibrariesMst (Name, CreatedDate, Status)
        VALUES (@Name, NOW(), 1);
        
        SELECT LibraryID, Name, CreatedDate, Status 
        FROM LibrariesMst 
        WHERE LibraryID = LAST_INSERT_ID()";

            return await connection.QueryFirstAsync<LibraryDto>(query, new { Name = libraryName });
        }

        public async Task<bool> UpdateLibrary(int id, LibraryDto libraryDto)
        {
            using var connection = _context.CreateConnection();

            // SQL query to update the library
            string query = @"
        UPDATE LibrariesMst 
        SET Name = @Name, Status = @Status
        WHERE LibraryID = @LibraryID";

            // Execute the query
            var affectedRows = await connection.ExecuteAsync(query, libraryDto);

            // Return true if at least one row was affected
            return affectedRows > 0;
        }
        public async Task<bool> DeleteLibrary(int id)
        {
            using var connection = _context.CreateConnection();
            string query = "DELETE FROM LibrariesMst WHERE LibraryID = @Id";
            var affectedRows = await connection.ExecuteAsync(query, new { Id = id });
            return affectedRows > 0;
        }
    }
}
