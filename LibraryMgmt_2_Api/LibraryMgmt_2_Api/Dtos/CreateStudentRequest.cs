using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace LibraryMgmt_2_Api.Dtos
{
    public class CreateStudentRequest
    {
     
        public int? StudentID { get; set; }
        public string? Tid { get; set; }

        [Required(ErrorMessage = "StudentName is required.")]
        [StringLength(100, ErrorMessage = "StudentName must be less than 100 characters.")]
        public string StudentName { get; set; } = null!;

        [Required(ErrorMessage = "DOJ is required.")]
        public DateTime DOJ { get; set; }

        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "MobileNumber must be a 10-digit number.")]
        public string? MobileNumber { get; set; }

        [Required(ErrorMessage = "LibraryID is required.")]
        public int? LibraryID { get; set; }

        [StringLength(100, ErrorMessage = "FatherName must be less than 100 characters.")]
        public string? FatherName { get; set; }

        [StringLength(200, ErrorMessage = "Address must be less than 200 characters.")]
        public string? Address { get; set; }

        public bool? Status { get; set; }

        [Range(1, 100, ErrorMessage = "SeatNumber must be between 1 and 100.")]
        public int? SeatNumber { get; set; }

        [RegularExpression(@"^[0-9]{12}$", ErrorMessage = "AadharNumber must be a 12-digit number.")]
        public string? AadharNumber { get; set; }

        // File uploads
     //   [FileExtensions(Extensions = "jpg,png,jpeg", ErrorMessage = "PhotographFile must be a jpg, png, or jpeg file.")]
        public IFormFile? PhotographFile { get; set; }

       // [FileExtensions(Extensions = "jpg,png,jpeg", ErrorMessage = "AadharFrontFile must be a jpg, png, or jpeg file.")]
        public IFormFile? AadharFrontFile { get; set; }

       // [FileExtensions(Extensions = "jpg,png,jpeg", ErrorMessage = "AadharBackFile must be a jpg, png, or jpeg file.")]
        public IFormFile? AadharBackFile { get; set; }

        // These will be set in the controller
        public string? PhotographUrl { get; set; }
        public string? AadharFrontUrl { get; set; }
        public string? AadharBackUrl { get; set; }
    }
}


//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class CreateStudentRequest
//    {

//        public int? StudentID { get; set; }
//        public string StudentName { get; set; } = null!;
//        public DateTime DOJ { get; set; }
//        public string? MobileNumber { get; set; }
//        public int? LibraryID { get; set; }
//        public string? FatherName { get; set; }
//        public string? Address { get; set; }
//        public bool? Status { get; set; }
//        public int? SeatNumber { get; set; }
//        public string? AadharNumber { get; set; }

//        // File uploads
//        public IFormFile? PhotographFile { get; set; }
//        public IFormFile? AadharFrontFile { get; set; }
//        public IFormFile? AadharBackFile { get; set; }

//        // These will be set in the controller
//        public string? PhotographUrl { get; set; }
//        public string? AadharFrontUrl { get; set; }
//        public string? AadharBackUrl { get; set; }
//    }


//}
