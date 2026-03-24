using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryMgmt_2_Api.Dtos
{
    public class LibraryDto
    {
        [JsonPropertyName("libraryId")]
        [Required(ErrorMessage = "LibraryID is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "LibraryID must be a positive number.")]
        public int LibraryID { get; set; }

    
        [Required(ErrorMessage = "Name is required.")]
        [StringLength(100, ErrorMessage = "Name must be less than 100 characters.")]
        public string Name { get; set; } = string.Empty;

    
        [Required(ErrorMessage = "CreateDate is required.")]
        public DateTime CreateDate { get; set; } = DateTime.Now;

     
        [Required(ErrorMessage = "Status is required.")]
        public bool Status { get; set; } = true;
    }
}



//using System.Text.Json.Serialization;

//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class LibraryDto
//    {
//        //public int LibraryID { get; set; }
//        //public string Name { get; set; } = string.Empty;
//        //public string? CreateDate { get; set; }
//        //public string? status { get; set; }


//        //public bool Status { get; set; } = true; // Default true (1)
//        [JsonPropertyName("libraryId")]
//        public int LibraryID { get; set; }

//        [JsonPropertyName("name")]
//        public string Name { get; set; } = string.Empty;

//        [JsonPropertyName("createDate")]
//        public DateTime CreateDate { get; set; } = DateTime.Now;

//        [JsonPropertyName("status")]
//        public bool Status { get; set; } = true;
//    }
//}
