using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Dtos
{
    public class CreateStudentResponse
    {
        [Required(ErrorMessage = "Success is required.")]
        public bool Success { get; set; }

        [Required(ErrorMessage = "Message is required.")]
        [StringLength(500, ErrorMessage = "Message must be less than 500 characters.")]
        public string Message { get; set; } = string.Empty;

        [Required(ErrorMessage = "Code is required.")]
        public int Code { get; set; }

        public int? StudentId { get; set; }

        [StringLength(100, ErrorMessage = "StudentName must be less than 100 characters.")]
        public string? StudentName { get; set; }

        [Url(ErrorMessage = "PhotographUrl must be a valid URL.")]
        public string? PhotographUrl { get; set; }

        [Url(ErrorMessage = "AadharFrontUrl must be a valid URL.")]
        public string? AadharFrontUrl { get; set; }

        [Url(ErrorMessage = "AadharBackUrl must be a valid URL.")]
        public string? AadharBackUrl { get; set; }
    }

    public class StudentViewModel
    {
        [Required(ErrorMessage = "Tid is required.")]
        public string Tid { get; set; }

        [Required(ErrorMessage = "StudentName is required.")]
        [StringLength(100, ErrorMessage = "StudentName must be less than 100 characters.")]
        public string StudentName { get; set; }

        [Required(ErrorMessage = "LibraryID is required.")]
        public int LibraryID { get; set; }

        [Required(ErrorMessage = "LibraryName is required.")]
        [StringLength(100, ErrorMessage = "LibraryName must be less than 100 characters.")]
        public string LibraryName { get; set; }

        [Range(1, 100, ErrorMessage = "SeatNumber must be between 1 and 100.")]
        public int? SeatNumber { get; set; }
    }
}

//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class CreateStudentResponse
//    {

//        public bool Success { get; set; }
//        public string Message { get; set; } = string.Empty;
//        public int Code { get; set; }
//        public int? StudentId { get; set; }
//        public string? StudentName { get; set; }
//        public string? PhotographUrl { get; set; }
//        public string? AadharFrontUrl { get; set; }
//        public string? AadharBackUrl { get; set; }

//    }

//    public class StudentViewModel
//    {
//        public string Tid { get; set; }
//        public string StudentName { get; set; }
//        public int LibraryID { get; set; }
//        public string LibraryName { get; set; }
//        public int? SeatNumber { get; set; }
//    }

//}
