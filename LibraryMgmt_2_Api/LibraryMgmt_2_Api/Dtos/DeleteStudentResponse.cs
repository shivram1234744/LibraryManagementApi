using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Dtos
{
    public class DeleteStudentResponse
    {
        [Required]
        public bool Success { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        public int Code { get; set; }

        public int? DeletedStudentId { get; set; }
    }
}

//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class DeleteStudentResponse
//    {
//        public bool Success { get; set; }
//        public string Message { get; set; } = string.Empty;
//        public int Code { get; set; }
//        public int? DeletedStudentId { get; set; }
//    }
//}
