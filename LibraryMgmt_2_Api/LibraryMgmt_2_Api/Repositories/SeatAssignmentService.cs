using Dapper;
using LibraryMgmt_2_Api.Dtos;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryMgmt_2_Api.Repositories
{
    public class SeatAssignmentService : ISeatAssignmentService
    {
        private readonly string _connectionString;

        public SeatAssignmentService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConStr");
        }

        public async Task<StudentSeatListResponse> GetStudentsForSeatAssignment(SeatAssignmentFilterDto filter = null)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    // Base query without WHERE clause
                    string baseQuery = @"
                        SELECT 
                            s.Tid,
                            s.StudentID,
                            s.StudentName,
                            s.DOJ,
                            s.FatherName,
                            s.MobileNumber,
                            s.Address,
                            s.Status,
                            s.SeatNumber,
                            s.LibraryID,
s.PhotographUrl,
                            l.Name as LibraryName
                        FROM StudentMst s
                        LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
                        WHERE 1=1";

                    var parameters = new DynamicParameters();
                    string whereClause = "";

                    // Apply filters only if filter object exists
                    if (filter != null)
                    {
                        // Status filter (default to active only if IncludeInactive is false)
                        if (!filter.IncludeInactive)
                        {
                            whereClause += " AND s.Status = 1";
                        }

                        // Search by name or TID (optional)
                        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
                        {
                            whereClause += " AND (s.StudentName LIKE @SearchTerm OR s.Tid LIKE @SearchTerm)";
                            parameters.Add("@SearchTerm", $"%{filter.SearchTerm}%");
                        }

                        // Library filter (optional)
                        if (filter.LibraryID.HasValue && filter.LibraryID.Value > 0)
                        {
                            whereClause += " AND s.LibraryID = @LibraryID";
                            parameters.Add("@LibraryID", filter.LibraryID.Value);
                        }

                        // Seat status filter (optional)
                        if (!string.IsNullOrWhiteSpace(filter.SeatStatus))
                        {
                            if (filter.SeatStatus.ToLower() == "assigned")
                            {
                                whereClause += " AND s.SeatNumber IS NOT NULL AND s.SeatNumber > 0";
                            }
                            else if (filter.SeatStatus.ToLower() == "unassigned")
                            {
                                whereClause += " AND (s.SeatNumber IS NULL OR s.SeatNumber = 0)";
                            }
                        }
                    }
                    else
                    {
                        // Default: only active students when no filter is provided
                        whereClause += " AND s.Status = 1";
                    }

                    // Get total count (without ORDER BY)
                    string countQuery = $@"
                        SELECT COUNT(*) 
                        FROM StudentMst s
                        LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
                        WHERE 1=1 {whereClause}";

                    var totalCount = await connection.ExecuteScalarAsync<int>(countQuery, parameters);

                    // Get the actual data with ordering
                    string dataQuery = $@"
                        {baseQuery} {whereClause}
                        ORDER BY s.LibraryID, s.SeatNumber, s.StudentName";

                    var students = await connection.QueryAsync<StudentSeatDto>(dataQuery, parameters);

                    return new StudentSeatListResponse
                    {
                        Students = students,
                        TotalCount = totalCount
                    };
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching students for seat assignment: {ex.Message}", ex);
            }
        }

        public async Task<StudentSeatDto> GetStudentByTid(string tid)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT 
                            s.Tid,
                            s.StudentID,
                            s.StudentName,
                            s.DOJ,
                            s.FatherName,
                            s.MobileNumber,
                            s.Address,
                            s.Status,
                            s.SeatNumber,
                            s.LibraryID,
                            l.Name as LibraryName
                        FROM StudentMst s
                        LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
                        WHERE s.Tid = @Tid";

                    var student = await connection.QueryFirstOrDefaultAsync<StudentSeatDto>(
                        query, new { Tid = tid });

                    return student;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error fetching student: {ex.Message}", ex);
            }
        }

        public async Task<bool> AssignSeatToStudent(AssignSeatDto assignSeat)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Validate student exists and is active
                            string checkStudentQuery = @"
                                SELECT COUNT(1) FROM StudentMst 
                                WHERE Tid = @Tid AND Status = 1";

                            int studentExists = await connection.ExecuteScalarAsync<int>(
                                checkStudentQuery, new { assignSeat.Tid }, transaction);

                            if (studentExists == 0)
                                throw new ArgumentException("Student not found or is inactive");

                            // Validate seat availability
                            bool isSeatAvailable = await ValidateSeatAvailabilityForTransaction(
                                connection, transaction, assignSeat.LibraryID, assignSeat.SeatNumber, assignSeat.Tid);

                            if (!isSeatAvailable)
                                throw new ArgumentException($"Seat {assignSeat.SeatNumber} is already assigned to another student");

                            // Update student's seat assignment
                            string updateQuery = @"
                                UPDATE StudentMst 
                                SET SeatNumber = @SeatNumber, 
                                    LibraryID = @LibraryID
                                WHERE Tid = @Tid";

                            int rowsAffected = await connection.ExecuteAsync(
                                updateQuery, assignSeat, transaction);

                            if (rowsAffected == 0)
                                throw new Exception("Failed to assign seat");

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error assigning seat: {ex.Message}", ex);
            }
        }

        public async Task<bool> RemoveSeatAssignment(string tid)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    using (var transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Get current seat info before removal
                            string getSeatQuery = @"
                                SELECT SeatNumber, LibraryID FROM StudentMst 
                                WHERE Tid = @Tid";

                            var currentSeat = await connection.QueryFirstOrDefaultAsync<dynamic>(
                                getSeatQuery, new { Tid = tid }, transaction);

                            if (currentSeat == null)
                                throw new ArgumentException("Student not found");

                            // Remove seat assignment
                            string updateQuery = @"
                                UPDATE StudentMst 
                                SET SeatNumber = NULL
                                WHERE Tid = @Tid";

                            int rowsAffected = await connection.ExecuteAsync(
                                updateQuery, new { Tid = tid }, transaction);

                            if (rowsAffected == 0)
                                throw new Exception("Failed to remove seat assignment");

                            transaction.Commit();
                            return true;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error removing seat assignment: {ex.Message}", ex);
            }
        }

        public async Task<IEnumerable<AvailableSeatDto>> GetAvailableSeats(int libraryId)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    // First, get all seat numbers that are currently occupied in this library
                    string occupiedSeatsQuery = @"
                        SELECT SeatNumber 
                        FROM StudentMst 
                        WHERE LibraryID = @LibraryID 
                        AND Status = 1 
                        AND SeatNumber IS NOT NULL 
                        AND SeatNumber > 0";

                    var occupiedSeats = await connection.QueryAsync<int>(occupiedSeatsQuery, new { LibraryID = libraryId });
                    var occupiedSeatSet = new HashSet<int>(occupiedSeats);

                    // Generate seat numbers 1-100 (or a reasonable range)
                    var allSeats = Enumerable.Range(1, 100);

                    var availableSeats = new List<AvailableSeatDto>();

                    foreach (var seatNumber in allSeats)
                    {
                        availableSeats.Add(new AvailableSeatDto
                        {
                            SeatNumber = seatNumber,
                            IsAvailable = !occupiedSeatSet.Contains(seatNumber),
                            AssignedToStudent = occupiedSeatSet.Contains(seatNumber) ? "Occupied" : ""
                        });
                    }

                    return availableSeats;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting available seats: {ex.Message}", ex);
            }
        }

        public async Task<SeatStatisticsDto> GetSeatStatistics()
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    // Overall statistics
                    string overallQuery = @"
                        SELECT 
                            COUNT(*) as TotalStudents,
                            SUM(CASE WHEN SeatNumber IS NOT NULL AND SeatNumber > 0 THEN 1 ELSE 0 END) as SeatsAssigned,
                            SUM(CASE WHEN SeatNumber IS NULL OR SeatNumber = 0 THEN 1 ELSE 0 END) as SeatsUnassigned
                        FROM StudentMst
                        WHERE Status = 1";

                    var stats = await connection.QueryFirstOrDefaultAsync<SeatStatisticsDto>(overallQuery);

                    if (stats == null)
                    {
                        stats = new SeatStatisticsDto
                        {
                            TotalStudents = 0,
                            SeatsAssigned = 0,
                            SeatsUnassigned = 0,
                            LibraryWiseStats = new Dictionary<int, LibrarySeatStats>()
                        };
                    }
                    else
                    {
                        // Get library-wise statistics
                        string libraryStatsQuery = @"
SELECT 
    IFNULL(s.LibraryID, 0) as LibraryID,
    IFNULL(l.Name, 'Unknown Library') as LibraryName,
    COUNT(*) as TotalStudents,
    SUM(CASE WHEN s.SeatNumber IS NOT NULL AND s.SeatNumber > 0 THEN 1 ELSE 0 END) as SeatsAssigned,
    SUM(CASE WHEN s.SeatNumber IS NULL OR s.SeatNumber = 0 THEN 1 ELSE 0 END) as SeatsUnassigned,
    0 as TotalSeatsCapacity,
    0 as AvailableSeats
FROM StudentMst s
LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
WHERE s.Status = 1
GROUP BY s.LibraryID, l.Name";

                        var libraryStats = await connection.QueryAsync<LibrarySeatStats>(libraryStatsQuery);
                        stats.LibraryWiseStats = libraryStats.ToDictionary(x => x.LibraryID, x => x);
                    }

                    return stats;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting seat statistics: {ex.Message}", ex);
            }
        }

        public async Task<bool> ValidateSeatAvailability(int libraryId, int seatNumber, string excludeTid = null)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    string query = @"
                        SELECT COUNT(1) FROM StudentMst 
                        WHERE LibraryID = @LibraryID 
                        AND SeatNumber = @SeatNumber 
                        AND Status = 1";

                    var parameters = new DynamicParameters();
                    parameters.Add("@LibraryID", libraryId);
                    parameters.Add("@SeatNumber", seatNumber);

                    if (!string.IsNullOrEmpty(excludeTid))
                    {
                        query += " AND Tid != @ExcludeTid";
                        parameters.Add("@ExcludeTid", excludeTid);
                    }

                    int count = await connection.ExecuteScalarAsync<int>(query, parameters);
                    return count == 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error validating seat availability: {ex.Message}", ex);
            }
        }

        private async Task<bool> ValidateSeatAvailabilityForTransaction(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int libraryId,
            int seatNumber,
            string excludeTid = null)
        {
            string query = @"
                SELECT COUNT(1) FROM StudentMst 
                WHERE LibraryID = @LibraryID 
                AND SeatNumber = @SeatNumber 
                AND Status = 1";

            var parameters = new DynamicParameters();
            parameters.Add("@LibraryID", libraryId);
            parameters.Add("@SeatNumber", seatNumber);

            if (!string.IsNullOrEmpty(excludeTid))
            {
                query += " AND Tid != @ExcludeTid";
                parameters.Add("@ExcludeTid", excludeTid);
            }

            int count = await connection.ExecuteScalarAsync<int>(query, parameters, transaction);
            return count == 0;
        }

        public async Task<IEnumerable<StudentSeatDto>> GetStudentsByLibrary(int libraryId, bool onlyWithSeats = false)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    string query = @"
                        SELECT 
                            s.Tid,
                            s.StudentID,
                            s.StudentName,
                            s.DOJ,
                            s.FatherName,
                            s.MobileNumber,
                            s.Address,
                            s.Status,
                            s.SeatNumber,
                            s.LibraryID,
                            l.Name as LibraryName
                        FROM StudentMst s
                        LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
                        WHERE s.LibraryID = @LibraryID 
                        AND s.Status = 1";

                    if (onlyWithSeats)
                    {
                        query += " AND s.SeatNumber IS NOT NULL AND s.SeatNumber > 0";
                    }

                    query += " ORDER BY s.SeatNumber, s.StudentName";

                    var students = await connection.QueryAsync<StudentSeatDto>(
                        query, new { LibraryID = libraryId });

                    return students;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error getting students by library: {ex.Message}", ex);
            }
        }

        //public async Task<IEnumerable<PaymentDto>> GetPaymentDetails(int? libraryId = null)
        //{
        //    using (var connection = new SqlConnection(_connectionString))
        //    {
        //        // Open the connection explicitly
        //        await connection.OpenAsync();

        //        // Define the SQL query
        //        string query = @"
        //    SELECT *
        //    FROM [vw_UpcomingDuePayments] 
        //    WHERE (@LibraryID IS NULL OR LibraryID = @LibraryID)
        //    ORDER BY DueDate ASC";

        //        // Execute the query with parameters
        //        var payments = await connection.QueryAsync<PaymentDto>(query, new { LibraryID = libraryId });

        //        // Return the results
        //        return payments;
        //    }
        //}

        public async Task<IEnumerable<PaymentDto>> GetUpcomingDuePaymentsAsync(int? libraryId)
        {
            using var connection = new MySqlConnection(_connectionString);

            var query = @"
                SELECT 
                    Tid, StudentID, StudentName, 
                    LibraryID, LibraryName, PaymentID, 
                    PaymentDate, SessionStartDate, Months, 
                    DueDate, DaysLeft, AmountPaid, 
                    PaymentType, SheetType
                FROM vw_UpcomingDuePayments
                WHERE (@LibraryID IS NULL OR LibraryID = @LibraryID)
                ORDER BY DueDate ASC";

            var parameters = new { LibraryID = libraryId };

            return await connection.QueryAsync<PaymentDto>(query, parameters);
        }

        public async Task<PaymentSummaryDto> GetPaymentSummaryAsync(int? libraryId)
        {
            using var connection = new MySqlConnection(_connectionString);

            var query = @"
                SELECT 
                    COUNT(*) AS TotalDue,
                    SUM(CASE WHEN DaysLeft < 0 THEN 1 ELSE 0 END) AS Overdue,
                    SUM(CASE WHEN DaysLeft >= 0 AND DaysLeft <= 7 THEN 1 ELSE 0 END) AS DueThisWeek
                FROM vw_UpcomingDuePayments
                WHERE (@LibraryID IS NULL OR LibraryID = @LibraryID)";

            var parameters = new { LibraryID = libraryId };

            return await connection.QueryFirstOrDefaultAsync<PaymentSummaryDto>(query, parameters);
        }
    }
}