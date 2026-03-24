using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Model
{
    public class StudentMst
    {
        public int Id { get; set; }   // Primary Key

  

        public int? StudentID { get; set; }

        public string StudentName { get; set; } = null!;

        public DateTime DOJ { get; set; }

        public string? FatherName { get; set; }

        public string MobileNumber { get; set; } = null!;
        [MaxLength(100)]
        public string? Address { get; set; }

        public byte[]? Photograph { get; set; }

        public bool? Status { get; set; }

        public int? LibraryID { get; set; }

        public int? SeatNumber { get; set; }

        public byte[]? AadharFront { get; set; }

        public byte[]? AadharBack { get; set; }

        public string? AadharFrontContentType { get; set; }

        public string? AadharBackContentType { get; set; }

        public string? AadharNumber { get; set; }

        public string? PhotographUrl { get; set; }

        public string? AadharFrontUrl { get; set; }

        public string? AadharBackUrl { get; set; }
    
}
}
