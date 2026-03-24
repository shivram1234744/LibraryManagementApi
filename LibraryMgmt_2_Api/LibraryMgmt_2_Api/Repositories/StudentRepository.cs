using Dapper;
using LibraryMgmt_2_Api.Data;
using LibraryMgmt_2_Api.Dtos;
using LibraryMgmt_2_Api.Model;
using Microsoft.Data.SqlClient;
using MySql.Data.MySqlClient;
using System.Data;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using MySqlConnection = MySql.Data.MySqlClient.MySqlConnection;
using MySqlCommand = MySql.Data.MySqlClient.MySqlCommand;
using MySqlException = MySql.Data.MySqlClient.MySqlException;

namespace LibraryMgmt_2_Api.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly DapperContext _context;
        private string _connectionString;

        public StudentRepository(DapperContext context, IConfiguration configuration)
        {
            _context = context;
            _connectionString= "Server=localhost;Database=kayderf3_;User ID=root;Password=8895;SslMode=Preferred;";
        }

        // ================ GET METHODS ================

        //get by tid

        public async Task<StudentDto> GetByTid(string Tid)
        {
            using var connection = _context.CreateConnection();
            string query = "Select * from StudentMst where tid =@Tid";
            return await connection.QueryFirstOrDefaultAsync<StudentDto>(query, new { Tid = Tid });
        }
       


        public async Task<PaymentResponseDto> AddPayment(AddPaymentDto payment)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    connection.Open();
                    // Validation
                    if (string.IsNullOrEmpty(payment.PaymentID))
                        throw new ArgumentException("Payment ID is required");

                    if (payment.AmountPaid <= 0)
                        throw new ArgumentException("Amount paid must be greater than 0");

                    if (payment.StudentAutoId <= 0)
                        throw new ArgumentException("Invalid student reference");

                    // Insert query using Dapper
                    string insertQuery = @"
                        INSERT INTO StudentPayment 
                        (Tid, StudentID, StudentAutoId, PaymentID, PaymentDate, 
                         AmountPaid, PaymentType, SheetType, Months, SessionStartDate)
                        VALUES 
                        (@Tid, @StudentID, @StudentAutoId, @PaymentID, @PaymentDate, 
                         @AmountPaid, @PaymentType, @SheetType, @Months, @SessionStartDate);
                        
                        SELECT CAST(LAST_INSERT_ID() as int);";

                    // Set default values if not provided
                    payment.PaymentDate = payment.PaymentDate ?? DateTime.Now;
                    payment.SessionStartDate = payment.SessionStartDate == DateTime.MinValue
                        ? DateTime.Now : payment.SessionStartDate;

                    // Execute insert and get the inserted receipt number
                    var parameters = new
                    {
                        payment.Tid,
                        payment.StudentID,
                        payment.StudentAutoId,
                        payment.PaymentID,
                        PaymentDate = payment.PaymentDate,
                        payment.AmountPaid,
                        payment.PaymentType,
                        payment.SheetType,
                        payment.Months,
                        SessionStartDate = payment.SessionStartDate
                    };

                    // Execute the insert
                    int rowsAffected = await connection.ExecuteAsync(insertQuery, parameters);

                    if (rowsAffected == 0)
                        throw new Exception("Payment insert failed — no rows affected");

                    // Retrieve the inserted payment to return
                    string selectQuery = @"
SELECT 
    ReceiptNumber, Tid, StudentID, StudentAutoId, PaymentID, 
    PaymentDate, AmountPaid, PaymentType, SheetType, Months, 
    SessionStartDate, IsDeleted
FROM StudentPayment 
WHERE StudentAutoId = @StudentAutoId 
AND PaymentID = @PaymentID 
ORDER BY ReceiptNumber DESC 
LIMIT 1";

                    var insertedPayment = await connection.QueryFirstOrDefaultAsync<PaymentResponseDto>(
                        selectQuery, new { payment.StudentAutoId, payment.PaymentID });

                    return insertedPayment;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error adding payment: {ex.Message}", ex);
            }
        }

        public async Task<(IEnumerable<StudentDto> students, int totalCount)> GetAllStudents(
     string searchTerm = null,
     List<int> libraryIds = null,
     int? status = null,
     int pageNumber = 1,
     int pageSize = 10)
        {
            using (var connection = _context.CreateConnection())
            {
                connection.Open();


                var baseQuery = @"
        SELECT 
            Id,
            Tid,
            StudentID,
            StudentName,
          DOJ,
            FatherName,
            MobileNumber,
            Address,
            Status,
            LibraryID,
            SeatNumber,
            AadharNumber,
            PhotographUrl,
            AadharFrontUrl,
            AadharBackUrl
        FROM StudentMst
        WHERE 1=1";

                var countQuery = "SELECT COUNT(*) FROM StudentMst WHERE 1=1";

                var parameters = new DynamicParameters();
                var countParams = new DynamicParameters();

                // 🔍 Search Filter
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var searchValue = $"%{searchTerm}%";

                    baseQuery += " AND (StudentName LIKE @searchTerm OR Tid LIKE @searchTerm)";
                    countQuery += " AND (StudentName LIKE @searchTerm OR Tid LIKE @searchTerm)";

                    parameters.Add("searchTerm", searchValue);
                    countParams.Add("searchTerm", searchValue);
                }

                // 📚 Library Filter
                if (libraryIds != null && libraryIds.Any())
                {
                    baseQuery += " AND LibraryID IN @libraryIds";
                    countQuery += " AND LibraryID IN @libraryIds";

                    parameters.Add("libraryIds", libraryIds);
                    countParams.Add("libraryIds", libraryIds);
                }

                // 🔘 Status Filter
                if (status.HasValue)
                {
                    if (status.Value == 0)
                    {
                        baseQuery += " AND (Status = 0 OR Status IS NULL)";
                        countQuery += " AND (Status = 0 OR Status IS NULL)";
                    }
                    else if (status.Value == 1)
                    {
                        baseQuery += " AND Status = 1";
                        countQuery += " AND Status = 1";
                    }
                    // status = -1 => no filter
                }
                else
                {
                    baseQuery += " AND Status = 1";
                    countQuery += " AND Status = 1";
                }

                // 📊 Pagination (MySQL)
                baseQuery += " ORDER BY Id DESC LIMIT @Offset, @PageSize";

                parameters.Add("Offset", (pageNumber - 1) * pageSize);
                parameters.Add("PageSize", pageSize);

                // 📈 Total Count
                var totalCount = await connection.ExecuteScalarAsync<int>(countQuery, countParams);

                // 📋 Data
                var students = await connection.QueryAsync<StudentDto>(baseQuery, parameters);

                return (students, totalCount);
            }
        }
        public async Task<StudentDto?> GetStudentById(int id)
        {
            try
            {
                using var connection = _context.CreateConnection();

                string query = @"
                    SELECT 
                        Id,
                        Tid,
                        StudentID,
                        StudentName,
                      DOJ,
                        FatherName,
                        MobileNumber,
                        Address,
                        Status,
                        LibraryID,
                        SeatNumber,
                        AadharNumber,
                        PhotographUrl,
                        AadharFrontUrl,
                        AadharBackUrl
                    FROM StudentMst
                    WHERE Id = @Id";

                var student = await connection.QueryFirstOrDefaultAsync<StudentDto>(query, new { Id = id });
                return student;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<int> GetNextStudentIdForLibrary(int? libraryId)
        {
            using var connection = _context.CreateConnection();

            if (!libraryId.HasValue)
            {
                string globalQuery = "SELECT IFNULL(MAX(StudentID), 0) + 1 FROM StudentMst";
                return await connection.ExecuteScalarAsync<int>(globalQuery);
            }

            string query = @"
        SELECT IFNULL(MAX(StudentID), 0) + 1 
        FROM StudentMst 
        WHERE LibraryID = @LibraryID";

            return await connection.ExecuteScalarAsync<int>(query, new { LibraryID = libraryId.Value });
        }

        //public async Task<IEnumerable<CreateStudentRequest>> GetStudentFewData()
        //{
        //    using (var connection = _context.CreateConnection())
        //    {
        //        string query = @"
        //    SELECT 
        //        s.Tid,
        //        s.StudentName,
        //        s.LibraryID,
        //        s.SeatNumber,
        //        l.Name as LibraryName
        //    FROM StudentMst s
        //    LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
        //    ORDER BY s.LibraryID";

        //        return await connection.QueryAsync<StudentMst>(query);
        //    }
        //}

        //public async Task<IEnumerable<StudentViewModel>> GetAllStudentsAsync()
        //{
        //    var students = new List<StudentViewModel>();

        //    using (var con = _context.CreateConnection())
        //    {
        //        const string query = @"
        //        SELECT 
        //            s.Tid,
        //            s.StudentName,
        //            s.LibraryID,
        //            s.SeatNumber,
        //            l.Name as LibraryName
        //        FROM StudentMst s
        //        LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
        //        ORDER BY s.LibraryID";



        //        await using (var cmd = new SqlCommand(query, con))
        //        await using (var reader = await cmd.ExecuteReaderAsync())
        //        {
        //            while (await reader.ReadAsync())
        //            {
        //                students.Add(new StudentViewModel
        //                {
        //                    Tid = reader.GetString(reader.GetOrdinal("Tid")),
        //                    StudentName = reader.GetString(reader.GetOrdinal("StudentName")),
        //                    LibraryID = reader.IsDBNull("LibraryID") ? 0 : reader.GetInt32("LibraryID"),
        //                    LibraryName = reader.IsDBNull("LibraryName") ? "Not Assigned" : reader.GetString("LibraryName"),
        //                    SeatNumber = reader.IsDBNull("SeatNumber") ? null : reader.GetInt32("SeatNumber")
        //                });
        //            }
        //        }


        //        return students;
        //    }
        //}
        public async Task<(IEnumerable<StudentViewModel> students, int totalCount)> GetAllStudentsAsync(
           string searchTerm = null,
           List<int>? libraryIds = null,
           bool includeUnassigned = false, 
           int pageNumber = 1,
           int pageSize = 10)
        {
            using (var connection = _context.CreateConnection())
            {
                connection.Open();

                // Base query
                string baseQuery = @"
        SELECT 
            s.Tid,
            s.StudentName,
            s.LibraryID,
            s.SeatNumber,
            l.Name as LibraryName
        FROM StudentMst s
        LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
        WHERE 1=1";

                // Count query
                string countQuery = "SELECT COUNT(*) FROM StudentMst s WHERE 1=1";

                var parameters = new DynamicParameters();

                // Add search filter (by name or TID)
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    baseQuery += " AND (s.StudentName LIKE @searchTerm OR s.Tid LIKE @searchTerm)";
                    countQuery += " AND (s.StudentName LIKE @searchTerm OR s.Tid LIKE @searchTerm)";
                    parameters.Add("searchTerm", $"%{searchTerm}%");
                }

                // Add library filter
                if (libraryIds != null && libraryIds.Any())
                {
                    if (includeUnassigned)
                    {
                        // Include students with no library (LibraryID is NULL or 0)
                        baseQuery += " AND (s.LibraryID IN @libraryIds OR s.LibraryID IS NULL OR s.LibraryID = 0)";
                        countQuery += " AND (s.LibraryID IN @libraryIds OR s.LibraryID IS NULL OR s.LibraryID = 0)";
                    }
                    else
                    {
                        // Only include students with specified libraries
                        baseQuery += " AND s.LibraryID IN @libraryIds";
                        countQuery += " AND s.LibraryID IN @libraryIds";
                    }
                    parameters.Add("libraryIds", libraryIds);
                }
                else if (includeUnassigned)
                {
                    // Only include students with no library (LibraryID is NULL or 0)
                    baseQuery += " AND (s.LibraryID IS NULL OR s.LibraryID = 0)";
                    countQuery += " AND (s.LibraryID IS NULL OR s.LibraryID = 0)";
                }

                // Add pagination
                baseQuery += " ORDER BY Id DESC LIMIT @Offset, @PageSize";
                parameters.Add("Offset", (pageNumber - 1) * pageSize);
                parameters.Add("PageSize", pageSize);

                // Get total count
                var totalCount = await connection.ExecuteScalarAsync<int>(countQuery, parameters);

                // Get students
                var students = await connection.QueryAsync<StudentViewModel>(baseQuery, parameters);

                return (students, totalCount);
            }
        }

        //public async Task<IEnumerable<StudentViewModel>> GetAllStudentsAsync()
        //{
        //    using var connection = _context.CreateConnection();

        //    const string query = @"
        //    SELECT 
        //        s.Tid,
        //        s.StudentName,
        //        s.LibraryID,
        //        s.SeatNumber,
        //        l.Name as LibraryName
        //    FROM StudentMst s
        //    LEFT JOIN LibrariesMst l ON s.LibraryID = l.LibraryID
        //    ORDER BY s.LibraryID";

        //    var students = await connection.QueryAsync<StudentViewModel>(query);

        //    return students;
        //}

        // ================ CREATE METHOD ================
        public async Task<string> GenerateTId(int libraryId)
        {
            using var connection = _context.CreateConnection();

            string query = @"
        SELECT TId 
        FROM StudentMst 
        WHERE LibraryID = @LibraryID 
        ORDER BY Id DESC 
        LIMIT 1";

            var lastTId = await connection.QueryFirstOrDefaultAsync<string>(query, new { LibraryID = libraryId });

            int nextNumber = 1;

            if (!string.IsNullOrEmpty(lastTId))
            {
                var numberPart = new string(lastTId.Skip(1).ToArray());

                if (int.TryParse(numberPart, out int lastNumber))
                {
                    nextNumber = lastNumber + 1;
                }
            }

            char prefix = (char)(64 + libraryId);

            return $"{prefix}{nextNumber}";
        }

        public async Task<CreateStudentResponse> CreateStudent(CreateStudentRequest request)
        {
            var response = new CreateStudentResponse();

            try
            {
                using var connection = _context.CreateConnection();

                string query = @"
        INSERT INTO StudentMst
        (
Tid,
            StudentID,
            StudentName,
            DOJ,
            MobileNumber,
            LibraryID,
            FatherName,
            Address,
            Status,
            SeatNumber,
            AadharNumber,
            PhotographUrl,
            AadharFrontUrl,
            AadharBackUrl
        )
        VALUES
        (
@Tid,
            @StudentID,
            @StudentName,
            @DOJ,
            @MobileNumber,
            @LibraryID,
            @FatherName,
            @Address,
            @Status,
            @SeatNumber,
            @AadharNumber,
            @PhotographUrl,
            @AadharFrontUrl,
            @AadharBackUrl
        );

        SELECT LAST_INSERT_ID();";

                var parameters = new DynamicParameters();


                parameters.Add("@Tid", request.Tid);
                parameters.Add("@StudentID", request.StudentID);
                parameters.Add("@StudentName", request.StudentName);
                parameters.Add("@DOJ", request.DOJ); // 👈 direct DateTime pass karo
                parameters.Add("@MobileNumber", request.MobileNumber);
                parameters.Add("@LibraryID", request.LibraryID);
                parameters.Add("@FatherName", request.FatherName);
                parameters.Add("@Address", request.Address);
                parameters.Add("@Status", request.Status ?? true);
                parameters.Add("@SeatNumber", request.SeatNumber);
                parameters.Add("@AadharNumber", request.AadharNumber);
                parameters.Add("@PhotographUrl", request.PhotographUrl);
                parameters.Add("@AadharFrontUrl", request.AadharFrontUrl);
                parameters.Add("@AadharBackUrl", request.AadharBackUrl);

                var insertedId = await connection.ExecuteScalarAsync<int>(query, parameters);

                if (insertedId > 0)
                {
                    response.Success = true;
                    response.Message = "Student registered successfully";
                    response.Code = 200;
                    response.StudentId = insertedId;
                    response.StudentName = request.StudentName;
                    response.PhotographUrl = request.PhotographUrl;
                    response.AadharFrontUrl = request.AadharFrontUrl;
                    response.AadharBackUrl = request.AadharBackUrl;
                }
                else
                {
                    response.Success = false;
                    response.Message = "Failed to register student";
                    response.Code = 400;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Database error: {ex.Message}";
                response.Code = 500;
            }

            return response;
        }
        // ================ UPDATE METHOD ================

        public async Task<UpdateStudentResponse> UpdateStudent(int id, UpdateStudentRequest request)
        {
            var response = new UpdateStudentResponse();

            try
            {
                using var connection = _context.CreateConnection();

                // ✅ Check if student exists using the ID parameter
                var existingStudent = await GetStudentById(id);
                if (existingStudent == null)
                {
                    response.Success = false;
                    response.Message = $"Student with ID {id} not found";
                    response.Code = 404;
                    return response;
                }

                var updateFields = new List<string>();
                var parameters = new DynamicParameters();

                // ✅ IMPORTANT: Use the id parameter, not request.StudentID
                parameters.Add("@Id", id, DbType.Int32);

                // ✅ Only update if value provided

                if (!string.IsNullOrEmpty(request.StudentName))
                {
                    updateFields.Add("StudentName = @StudentName");
                    parameters.Add("@StudentName", request.StudentName, DbType.String, size: 100);
                }

                if (request.StudentID.HasValue)
                {
                    updateFields.Add("StudentID = @StudentID");
                    parameters.Add("@StudentID", request.StudentID.Value, DbType.Int32);
                }

                if (request.DOJ.HasValue)
                {
                    updateFields.Add("DOJ = @DOJ");
                    parameters.Add("@DOJ", request.DOJ.Value, DbType.Date);
                }

                if (!string.IsNullOrEmpty(request.MobileNumber))
                {
                    updateFields.Add("MobileNumber = @MobileNumber");
                    parameters.Add("@MobileNumber", request.MobileNumber, DbType.String, size: 15);
                }

                if (request.LibraryID.HasValue)
                {
                    updateFields.Add("LibraryID = @LibraryID");
                    parameters.Add("@LibraryID", request.LibraryID.Value, DbType.Int32);
                }

                if (!string.IsNullOrEmpty(request.FatherName))
                {
                    updateFields.Add("FatherName = @FatherName");
                    parameters.Add("@FatherName", request.FatherName, DbType.String, size: 100);
                }

                if (!string.IsNullOrEmpty(request.Address))
                {
                    updateFields.Add("Address = @Address");
                    parameters.Add("@Address", request.Address, DbType.String, size: 250);
                }

                if (request.Status.HasValue)
                {
                    updateFields.Add("Status = @Status");
                    parameters.Add("@Status", request.Status.Value, DbType.Boolean);
                }

                if (request.SeatNumber.HasValue)
                {
                    updateFields.Add("SeatNumber = @SeatNumber");
                    parameters.Add("@SeatNumber", request.SeatNumber.Value, DbType.Int32);
                }

                if (!string.IsNullOrEmpty(request.AadharNumber))
                {
                    updateFields.Add("AadharNumber = @AadharNumber");
                    parameters.Add("@AadharNumber", request.AadharNumber, DbType.String, size: 12);
                }

                // ✅ File URLs (only if new file uploaded)
                if (!string.IsNullOrEmpty(request.PhotographUrl))
                {
                    updateFields.Add("PhotographUrl = @PhotographUrl");
                    parameters.Add("@PhotographUrl", request.PhotographUrl, DbType.String, size: 500);
                }

                if (!string.IsNullOrEmpty(request.AadharFrontUrl))
                {
                    updateFields.Add("AadharFrontUrl = @AadharFrontUrl");
                    parameters.Add("@AadharFrontUrl", request.AadharFrontUrl, DbType.String, size: 500);
                }

                if (!string.IsNullOrEmpty(request.AadharBackUrl))
                {
                    updateFields.Add("AadharBackUrl = @AadharBackUrl");
                    parameters.Add("@AadharBackUrl", request.AadharBackUrl, DbType.String, size: 500);
                }

                // ✅ No fields provided
                if (updateFields.Count == 0)
                {
                    response.Success = false;
                    response.Message = "No fields provided for update";
                    response.Code = 400;
                    return response;
                }

            string query = $@"
            UPDATE StudentMst 
            SET {string.Join(", ", updateFields)}
            WHERE Id = @Id";

                var result = await connection.ExecuteAsync(query, parameters);

                if (result > 0)
                {
                    response.Success = true;
                    response.Message = "Student updated successfully";
                    response.Code = 200;
                    // ✅ Use the id parameter for response
                    response.StudentId = id;
                    response.StudentName = request.StudentName ?? existingStudent.StudentName;
                }
                else
                {
                    response.Success = false;
                    response.Message = "Update failed - no rows affected";
                    response.Code = 400;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = ex.Message;
                response.Code = 500;
            }

            return response;
        }

        // ================ DELETE METHODS ================

        // Hard delete (permanently remove from database)
        public async Task<DeleteStudentResponse> DeleteStudent(int id)
        {
            var response = new DeleteStudentResponse();

            try
            {
                using var connection = _context.CreateConnection();

                // First check if student exists
                var existingStudent = await GetStudentById(id);
                if (existingStudent == null)
                {
                    response.Success = false;
                    response.Message = $"Student with ID {id} not found";
                    response.Code = 404;
                    return response;
                }

                string query = "DELETE FROM StudentMst WHERE Id = @Id";
                var result = await connection.ExecuteAsync(query, new { Id = id });

                if (result > 0)
                {
                    response.Success = true;
                    response.Message = "Student deleted successfully";
                    response.Code = 200;
                    response.DeletedStudentId = id;
                }
                else
                {
                    response.Success = false;
                    response.Message = "Failed to delete student";
                    response.Code = 400;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Database error: {ex.Message}";
                response.Code = 500;
            }

            return response;
        }

        // Soft delete (just set Status = false)
        public async Task<DeleteStudentResponse> SoftDeleteStudent(int id)
        {
            var response = new DeleteStudentResponse();

            try
            {
                using var connection = _context.CreateConnection();

                // First check if student exists
                var existingStudent = await GetStudentById(id);
                if (existingStudent == null)
                {
                    response.Success = false;
                    response.Message = $"Student with ID {id} not found";
                    response.Code = 404;
                    return response;
                }

                string query = "UPDATE StudentMst SET Status = 0 WHERE Id = @Id";
                var result = await connection.ExecuteAsync(query, new { Id = id });

                if (result > 0)
                {
                    response.Success = true;
                    response.Message = "Student deactivated successfully";
                    response.Code = 200;
                    response.DeletedStudentId = id;
                }
                else
                {
                    response.Success = false;
                    response.Message = "Failed to deactivate student";
                    response.Code = 400;
                }
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Database error: {ex.Message}";
                response.Code = 500;
            }

            return response;
        }



        public async Task<PaymentResponseDto> GetPaymentByReceiptNumber(string receiptNumber)
        {
            using (var connection = _context.CreateConnection())
            {

                string query = @"
                    SELECT 
                        ReceiptNumber, Tid, StudentID, StudentAutoId, PaymentID, 
                        PaymentDate, AmountPaid, PaymentType, SheetType, Months, 
                        SessionStartDate, IsDeleted
                    FROM StudentPayment 
                    WHERE ReceiptNumber = @ReceiptNumber";

                var payment = await connection.QueryFirstOrDefaultAsync<PaymentResponseDto>(
                    query, new { ReceiptNumber = receiptNumber });

                return payment;
            }
        }



        public async Task<bool> SoftDeletePayment(int receiptNumber)//, int studentAutoId)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    // Validation
                    if (receiptNumber <= 0)
                        throw new ArgumentException("Valid Receipt Number is required");

                    //if (studentAutoId <= 0)
                    //    throw new ArgumentException("Valid Student Auto ID is required");

                    // Check if payment exists and belongs to the student
                    string checkQuery = @"
                        SELECT COUNT(1) FROM StudentPayment 
                        WHERE ReceiptNumber = @ReceiptNumber 
                        
                        AND IsDeleted = 0";

                    int paymentExists = await connection.ExecuteScalarAsync<int>(checkQuery,
                        new { ReceiptNumber = receiptNumber});

                    if (paymentExists == 0)
                        throw new ArgumentException("Payment not found or already deleted");

                    // Soft delete - update IsDeleted to 1
                    string deleteQuery = @"
                        UPDATE StudentPayment 
                        SET IsDeleted = 1
                        WHERE ReceiptNumber = @ReceiptNumber 
                        
                        AND IsDeleted = 0";

                    int rowsAffected = await connection.ExecuteAsync(deleteQuery,
                        new { ReceiptNumber = receiptNumber});

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error deleting payment: {ex.Message}", ex);
            }
        }

        public Task<StudentDto?> GetStudentByStudentId(int studentId)
        {
            throw new NotImplementedException();
        }

        public Task<UpdateStudentResponse> UpdateStudent(UpdateStudentRequest request)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<StudentDto>> GetAllStudents()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<CreateStudentRequest>> GetStudentFewData()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<StudentViewModel>> GetAllStudentsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<(IEnumerable<StudentViewModel> students, int totalCount)> GetAllStudentsAsync(string searchTerm = null, List<int> libraryIds = null, int pageNumber = 1, int pageSize = 10)
        {
            throw new NotImplementedException();
        }
    }
}