using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Dtos
{
    public class UpdateStudentResponse
    {
        [Required(ErrorMessage = "Success status is required")]
        public bool Success { get; set; }

        [Required(ErrorMessage = "Message is required")]
        [StringLength(500, ErrorMessage = "Message cannot exceed 500 characters")]
        public string Message { get; set; } = string.Empty;

        [Required(ErrorMessage = "Code is required")]
        [Range(0, int.MaxValue, ErrorMessage = "Invalid response code")]
        public int Code { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Invalid Student ID")]
        public int? StudentId { get; set; }

        [StringLength(100, ErrorMessage = "Student name cannot exceed 100 characters")]
        public string? StudentName { get; set; }

    
        public string? PhotographUrl { get; set; }

  
        public string? AadharFrontUrl { get; set; }

    
        public string? AadharBackUrl { get; set; }
    }
}








//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class UpdateStudentResponse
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
//}
