using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace LibraryMgmt_2_Api.Dtos
{
    public class GetAllStudentsResponse
    {
        [Required]
        public bool Success { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        public int Code { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int TotalCount { get; set; }

        [Required]
        public List<StudentDto> Students { get; set; } = new List<StudentDto>();

        [Required]
        [Range(1, int.MaxValue)]
        public int CurrentPage { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int PageSize { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int TotalPages { get; set; }
    }
}


//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class GetAllStudentsResponse
//    {
//        public bool Success { get; set; }
//        public string Message { get; set; } = string.Empty;
//        public int Code { get; set; }
//        public int TotalCount { get; set; }
//        public List<StudentDto> Students { get; set; } = new List<StudentDto>();


//        public int CurrentPage { get; set; }
//        public int PageSize { get; set; }
//        public int TotalPages { get; set; }

//    }
//}
