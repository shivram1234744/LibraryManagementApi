using LibraryMgmt_2_Api.Dtos;

namespace LibraryMgmt_2_Api.Repositories
{
    public interface ISeatAssignmentService
    {
        Task<StudentSeatListResponse> GetStudentsForSeatAssignment(SeatAssignmentFilterDto filter = null);
   
        Task<StudentSeatDto> GetStudentByTid(string tid);
        Task<bool> AssignSeatToStudent(AssignSeatDto assignSeat);
        Task<bool> RemoveSeatAssignment(string tid);
        Task<IEnumerable<AvailableSeatDto>> GetAvailableSeats(int libraryId);
        Task<PaymentSummaryDto> GetPaymentSummaryAsync(int? libraryId);
        Task<SeatStatisticsDto> GetSeatStatistics();
        Task<bool> ValidateSeatAvailability(int libraryId, int seatNumber, string excludeTid = null);
        Task<IEnumerable<StudentSeatDto>> GetStudentsByLibrary(int libraryId, bool onlyWithSeats = false);

        Task<IEnumerable<PaymentDto>> GetUpcomingDuePaymentsAsync(int? libraryId);
    }
}
