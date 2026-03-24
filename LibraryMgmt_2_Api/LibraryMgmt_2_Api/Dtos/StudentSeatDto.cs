using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Dtos
{
    public class SeatAssignmentFilterDto
    {
        [StringLength(100, ErrorMessage = "Search term cannot exceed 100 characters")]
        public string SearchTerm { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Library ID")]
        public int? LibraryID { get; set; }

        [RegularExpression("assigned|unassigned", ErrorMessage = "Seat status must be 'assigned' or 'unassigned'")]
        public string SeatStatus { get; set; }

        public bool IncludeInactive { get; set; } = false;
    }

    public class StudentSeatListResponse
    {
        [Required]
        public IEnumerable<StudentSeatDto> Students { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Total count must be a positive number")]
        public int TotalCount { get; set; }
    }

    public class StudentSeatDto
    {
        [Required]
        [StringLength(50, ErrorMessage = "Tid cannot exceed 50 characters")]
        public string Tid { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Student ID")]
        public int StudentID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Student name cannot exceed 100 characters")]
        public string StudentName { get; set; }

        [Required]
        public DateTime DOJ { get; set; }

       

        [StringLength(100, ErrorMessage = "Father's name cannot exceed 100 characters")]
        public string FatherName { get; set; }

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Invalid mobile number")]
        public string MobileNumber { get; set; }

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string Address { get; set; }

        [Required]
        public bool Status { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Seat Number")]
        public int? SeatNumber { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Library ID")]
        public int LibraryID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Library name cannot exceed 100 characters")]
        public string LibraryName { get; set; }

        [Url(ErrorMessage = "Invalid URL format")]
        public string PhotographUrl { get; set; }
    }

    public class AssignSeatDto
    {
        [Required]
        [StringLength(50, ErrorMessage = "Tid cannot exceed 50 characters")]
        public string Tid { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Seat Number")]
        public int SeatNumber { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Library ID")]
        public int LibraryID { get; set; }
    }

    public class SeatStatisticsDto
    {
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Total students must be a positive number")]
        public int TotalStudents { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Seats assigned must be a positive number")]
        public int SeatsAssigned { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Seats unassigned must be a positive number")]
        public int SeatsUnassigned { get; set; }

        [Required]
        public Dictionary<int, LibrarySeatStats> LibraryWiseStats { get; set; }
    }

    public class LibrarySeatStats
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Library ID")]
        public int LibraryID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Library name cannot exceed 100 characters")]
        public string LibraryName { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Total students must be a positive number")]
        public int TotalStudents { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Seats assigned must be a positive number")]
        public int SeatsAssigned { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Seats unassigned must be a positive number")]
        public int SeatsUnassigned { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Total seats capacity must be a positive number")]
        public int TotalSeatsCapacity { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Available seats must be a positive number")]
        public int AvailableSeats { get; set; }
    }

    public class AvailableSeatDto
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Seat Number")]
        public int SeatNumber { get; set; }

        [Required]
        public bool IsAvailable { get; set; }

        [StringLength(100, ErrorMessage = "Assigned student name cannot exceed 100 characters")]
        public string AssignedToStudent { get; set; }
    }
}







//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class SeatAssignmentFilterDto
//    {
//        public string SearchTerm { get; set; }
//        public int? LibraryID { get; set; }
//        public string SeatStatus { get; set; } // "assigned", "unassigned", or null for all
//        public bool IncludeInactive { get; set; } = false;
//    }
//    public class StudentSeatListResponse
//    {
//        public IEnumerable<StudentSeatDto> Students { get; set; }
//        public int TotalCount { get; set; }
//    }
//    public class StudentSeatDto
//    {
//        public string Tid { get; set; }
//        public int StudentID { get; set; }
//        public string StudentName { get; set; }
//        public DateTime DOJ { get; set; }
//        public string FatherName { get; set; }
//        public string MobileNumber { get; set; }
//        public string Address { get; set; }
//        public bool Status { get; set; }
//        public int? SeatNumber { get; set; }
//        public int LibraryID { get; set; }
//        public string LibraryName { get; set; }
//        public string PhotographUrl { get; set; } // Optional: URL for student photo
//    }

//    public class AssignSeatDto
//    {
//        public string Tid { get; set; }
//        public int SeatNumber { get; set; }
//        public int LibraryID { get; set; }
//    }



//    public class SeatStatisticsDto
//    {
//        public int TotalStudents { get; set; }
//        public int SeatsAssigned { get; set; }
//        public int SeatsUnassigned { get; set; }
//        public Dictionary<int, LibrarySeatStats> LibraryWiseStats { get; set; }
//    }

//    public class LibrarySeatStats
//    {
//        public int LibraryID { get; set; }
//        public string LibraryName { get; set; }
//        public int TotalStudents { get; set; }
//        public int SeatsAssigned { get; set; }
//        public int SeatsUnassigned { get; set; }
//        public int TotalSeatsCapacity { get; set; }
//        public int AvailableSeats { get; set; }
//    }

//    public class AvailableSeatDto
//    {
//        public int SeatNumber { get; set; }
//        public bool IsAvailable { get; set; }
//        public string AssignedToStudent { get; set; }
//    }
//}
