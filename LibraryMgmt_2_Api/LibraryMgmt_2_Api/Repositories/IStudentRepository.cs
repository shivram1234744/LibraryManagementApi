using LibraryMgmt_2_Api.Dtos;
using LibraryMgmt_2_Api.Model;

namespace LibraryMgmt_2_Api.Repositories
{
    public interface IStudentRepository
    {
        // Get methods
        Task<IEnumerable<StudentDto>> GetAllStudents();
     
        Task<StudentDto?> GetStudentById(int id);

      

        Task<PaymentResponseDto> AddPayment(AddPaymentDto payment);

         Task<(IEnumerable<StudentViewModel> students, int totalCount)> GetAllStudentsAsync(
            string searchTerm = null,
            List<int> libraryIds = null,
            bool includeUnassigned = false,
            int pageNumber = 1,
            int pageSize = 10);
        Task<(IEnumerable<StudentViewModel> students, int totalCount)> GetAllStudentsAsync(
     string searchTerm = null,
     List<int> libraryIds = null,
     int pageNumber = 1,
     int pageSize = 10);

        Task<PaymentResponseDto> GetPaymentByReceiptNumber(string receiptNumber);

        Task<bool> SoftDeletePayment(int receiptNumber);
        Task<StudentDto?> GetStudentByStudentId(int studentId);

        // Create method
        Task<int> GetNextStudentIdForLibrary(int? libraryId);
        Task<string> GenerateTId(int libraryId);
        Task<(IEnumerable<StudentDto> students, int totalCount)> GetAllStudents(
           string searchTerm = null, List<int> libraryIds = null,
           int? status = null, int pageNumber = 1, int pageSize = 10);
        Task<CreateStudentResponse> CreateStudent(CreateStudentRequest request);

        //get data by tid
        Task<StudentDto> GetByTid(string Tid);

        // Update method
        Task<UpdateStudentResponse> UpdateStudent(int id,UpdateStudentRequest request);

        // Delete methods
        Task<DeleteStudentResponse> DeleteStudent(int id);

        public  Task<IEnumerable<CreateStudentRequest>> GetStudentFewData();
        Task<IEnumerable<StudentViewModel>> GetAllStudentsAsync();
        Task<DeleteStudentResponse> SoftDeleteStudent(int id); // If you want soft delete (just set Status = false)

        // Not implemented from previous
        Task<int> Update(StudentMst student) => throw new NotImplementedException();
        Task<int> Delete(int id) => throw new NotImplementedException();
        Task<IEnumerable<StudentMst>> GetAll() => throw new NotImplementedException();
        Task<StudentMst?> GetById(int id) => throw new NotImplementedException();
     
    }
}