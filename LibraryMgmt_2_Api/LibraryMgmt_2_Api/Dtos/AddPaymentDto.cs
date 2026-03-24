using System;
using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Dtos
{
    public class AddPaymentDto
    {
        [Required(ErrorMessage = "PaymentID is required")]
        [StringLength(50, ErrorMessage = "PaymentID must be less than 50 characters")]
        public string? PaymentID { get; set; }

        [Required(ErrorMessage = "StudentID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "StudentID must be a positive number")]
        public int StudentID { get; set; }

        [Required(ErrorMessage = "PaymentDate is required")]
        [DataType(DataType.DateTime, ErrorMessage = "Invalid PaymentDate")]
        public DateTime? PaymentDate { get; set; }

        [Required(ErrorMessage = "AmountPaid is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "AmountPaid must be greater than 0")]
        public decimal AmountPaid { get; set; }

        [Required(ErrorMessage = "PaymentType is required")]
        [StringLength(50, ErrorMessage = "PaymentType must be less than 50 characters")]
        public string PaymentType { get; set; }

        [StringLength(50, ErrorMessage = "SheetType must be less than 50 characters")]
        public string? SheetType { get; set; }

        [Required(ErrorMessage = "Months is required")]
        [Range(1, 12, ErrorMessage = "Months must be between 1 and 12")]
        public int Months { get; set; }

        [Required(ErrorMessage = "SessionStartDate is required")]
        [DataType(DataType.DateTime, ErrorMessage = "Invalid SessionStartDate")]
        public DateTime SessionStartDate { get; set; }

        [Required(ErrorMessage = "IsDeleted is required")]
        [Range(0, 1, ErrorMessage = "IsDeleted must be 0 or 1")]
        public int IsDeleted { get; set; } = 0; // Default 0 (not deleted)

        [Required(ErrorMessage = "Tid is required")]
        [StringLength(50, ErrorMessage = "Tid must be less than 50 characters")]
        public string Tid { get; set; }

        [Required(ErrorMessage = "StudentAutoId is required")]
        [Range(1, int.MaxValue, ErrorMessage = "StudentAutoId must be a positive number")]
        public int StudentAutoId { get; set; }
    }
}