using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Dtos
{
    public class StudentDto
    {
        [Required(ErrorMessage = "ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid ID")]
        public int Id { get; set; }

        [StringLength(50, ErrorMessage = "Transaction ID cannot exceed 50 characters")]
        public string? Tid { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Student ID")]
        public int? StudentID { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string StudentName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of joining is required")]
        public DateTime DOJ { get; set; }

        [StringLength(100, ErrorMessage = "Father's name cannot exceed 100 characters")]
        public string? FatherName { get; set; }

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Invalid mobile number")]
        public string? MobileNumber { get; set; }

        [StringLength(200, ErrorMessage = "Address cannot exceed 200 characters")]
        public string? Address { get; set; }

        public bool? Status { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Library ID")]
        public int? LibraryID { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Seat Number")]
        public int? SeatNumber { get; set; }

        [RegularExpression(@"^[0-9]{12}$", ErrorMessage = "Aadhar number must be 12 digits")]
        public string? AadharNumber { get; set; }

     
        public string? PhotographUrl { get; set; }

   
        public string? AadharFrontUrl { get; set; }

 
        public string? AadharBackUrl { get; set; }
    }
}




//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class StudentDto
//    {

//            public int Id { get; set; }
//            public string? Tid { get; set; }
//            public int? StudentID { get; set; }
//            public string StudentName { get; set; } = string.Empty;
//            public DateTime DOJ { get; set; }
//            public string? FatherName { get; set; }
//            public string? MobileNumber { get; set; }
//            public string? Address { get; set; }
//            public bool? Status { get; set; }
//            public int? LibraryID { get; set; }
//            public int? SeatNumber { get; set; }
//            public string? AadharNumber { get; set; }
//            public string? PhotographUrl { get; set; }
//            public string? AadharFrontUrl { get; set; }
//            public string? AadharBackUrl { get; set; }

//    }
//}
