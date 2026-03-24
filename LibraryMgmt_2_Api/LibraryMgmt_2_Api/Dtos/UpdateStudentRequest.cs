using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LibraryMgmt_2_Api.Dtos
{
    public class UpdateStudentRequest
    {
        [Required(ErrorMessage = "ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid ID")]
        public int Id { get; set; }  // Primary key

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Student ID")]
        public int? StudentID { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, ErrorMessage = "Student name cannot exceed 100 characters")]
        public string StudentName { get; set; } = null!;

        public DateTime? DOJ { get; set; }

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Invalid mobile number")]
        public string? MobileNumber { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Library ID")]
        public int? LibraryID { get; set; }

        [StringLength(100, ErrorMessage = "Father's name cannot exceed 100 characters")]
        public string? FatherName { get; set; }

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? Address { get; set; }

        public bool? Status { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Seat Number")]
        public int? SeatNumber { get; set; }

        [RegularExpression(@"^[0-9]{12}$", ErrorMessage = "Aadhar number must be 12 digits")]
        public string? AadharNumber { get; set; }

        // File uploads (optional for update)
        public IFormFile? PhotographFile { get; set; }

        public IFormFile? AadharFrontFile { get; set; }

        public IFormFile? AadharBackFile { get; set; }

        // Existing URLs (keep if no new file)
 
        public string? PhotographUrl { get; set; }

      
        public string? AadharFrontUrl { get; set; }

   
        public string? AadharBackUrl { get; set; }
    }
}








//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class UpdateStudentRequest
//    {
//         public int Id { get; set; }  // Primary key
//        public int? StudentID { get; set; }
//        public string StudentName { get; set; } = null!;
//        public DateTime? DOJ { get; set; }
//        public string? MobileNumber { get; set; }
//        public int? LibraryID { get; set; }
//        public string? FatherName { get; set; }
//        public string? Address { get; set; }
//        public bool? Status { get; set; }
//        public int? SeatNumber { get; set; }
//        public string? AadharNumber { get; set; }

//        // File uploads (optional for update)
//        public IFormFile? PhotographFile { get; set; }
//        public IFormFile? AadharFrontFile { get; set; }
//        public IFormFile? AadharBackFile { get; set; }

//        // Existing URLs (keep if no new file)
//        public string? PhotographUrl { get; set; }
//        public string? AadharFrontUrl { get; set; }
//        public string? AadharBackUrl { get; set; }
//    }
//}
