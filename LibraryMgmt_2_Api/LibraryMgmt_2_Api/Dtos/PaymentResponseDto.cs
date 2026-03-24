using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Dtos
{
    public class PaymentResponseDto
    {
        [Required(ErrorMessage = "Receipt number is required")]
        [StringLength(50, ErrorMessage = "Receipt number cannot exceed 50 characters")]
        public string ReceiptNumber { get; set; }

        [Required(ErrorMessage = "Transaction ID is required")]
        [StringLength(50, ErrorMessage = "Transaction ID cannot exceed 50 characters")]
        public string Tid { get; set; }

        [Required(ErrorMessage = "Student ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Student ID")]
        public int StudentID { get; set; }

        [Required(ErrorMessage = "Student Auto ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Student Auto ID")]
        public int StudentAutoId { get; set; }

        [Required(ErrorMessage = "Payment ID is required")]
        [StringLength(50, ErrorMessage = "Payment ID cannot exceed 50 characters")]
        public string PaymentID { get; set; }

        [Required(ErrorMessage = "Payment date is required")]
        public DateTime PaymentDate { get; set; }

        [Required(ErrorMessage = "Amount paid is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal AmountPaid { get; set; }

        [Required(ErrorMessage = "Payment type is required")]
        [StringLength(20, ErrorMessage = "Payment type cannot exceed 20 characters")]
        public string PaymentType { get; set; }

        [Required(ErrorMessage = "Sheet type is required")]
        [StringLength(20, ErrorMessage = "Sheet type cannot exceed 20 characters")]
        public string SheetType { get; set; }

        [Required(ErrorMessage = "Months is required")]
        [Range(1, 24, ErrorMessage = "Months must be between 1-24")]
        public int Months { get; set; }

        [Required(ErrorMessage = "Session start date is required")]
        public DateTime SessionStartDate { get; set; }

        [Required]
        public bool IsDeleted { get; set; }
    }
}









//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class PaymentResponseDto
//    {
//        public string ReceiptNumber { get; set; }
//        public string Tid { get; set; }
//        public int StudentID { get; set; }
//        public int StudentAutoId { get; set; }
//        public string PaymentID { get; set; }
//        public DateTime PaymentDate { get; set; }
//        public decimal AmountPaid { get; set; }
//        public string PaymentType { get; set; }
//        public string SheetType { get; set; }
//        public int Months { get; set; }
//        public DateTime SessionStartDate { get; set; }
//        public bool IsDeleted { get; set; }
//    }
//}
