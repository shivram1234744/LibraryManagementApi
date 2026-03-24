using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryMgmt_2_Api.Dtos
{
    public class PaymentDto
    {
        [Required(ErrorMessage = "Transaction ID is required")]
        [StringLength(50, ErrorMessage = "Tid cannot exceed 50 characters")]
        public string Tid { get; set; }

        [Required(ErrorMessage = "Student ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Student ID")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [StringLength(100, ErrorMessage = "Student name cannot exceed 100 characters")]
        public string StudentName { get; set; }

        [Required(ErrorMessage = "Library ID is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Invalid Library ID")]
        public int LibraryId { get; set; }

        [Required(ErrorMessage = "Library name is required")]
        [StringLength(100, ErrorMessage = "Library name cannot exceed 100 characters")]
        public string LibraryName { get; set; }

        [Required(ErrorMessage = "Payment ID is required")]
        [StringLength(50, ErrorMessage = "Payment ID cannot exceed 50 characters")]
        public string PaymentId { get; set; }

        [Required(ErrorMessage = "Payment date is required")]
        public DateTime PaymentDate { get; set; }

        [Required(ErrorMessage = "Session start date is required")]
        public DateTime SessionStartDate { get; set; }

        [Required(ErrorMessage = "Months is required")]
        [Range(1, 24, ErrorMessage = "Months must be between 1-24")]
        public int Months { get; set; }

        [Required(ErrorMessage = "Due date is required")]
        public DateTime DueDate { get; set; }

        [Required(ErrorMessage = "Days left is required")]
        [Range(0, 365, ErrorMessage = "Invalid days left value")]
        public int DaysLeft { get; set; }

        [Required(ErrorMessage = "Amount paid is required")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be positive")]
        public decimal AmountPaid { get; set; }

        [Required(ErrorMessage = "Payment type is required")]
        [StringLength(20, ErrorMessage = "Payment type cannot exceed 20 characters")]
        public string PaymentType { get; set; }

        [Required(ErrorMessage = "Sheet type is required")]
        [StringLength(20, ErrorMessage = "Sheet type cannot exceed 20 characters")]
        public string SheetType { get; set; }
    }

    public class PaymentSummaryDto
    {
        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Total due must be positive")]
        public int TotalDue { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Overdue must be positive")]
        public int Overdue { get; set; }

        [Required]
        [Range(0, int.MaxValue, ErrorMessage = "Due this week must be positive")]
        public int DueThisWeek { get; set; }
    }
}




//namespace LibraryMgmt_2_Api.Dtos
//{
//    public class PaymentDto
//    {
//        //public int Tid { get; set; }
//        //public int StudentId { get; set; }
//        //public decimal AmountPaid { get; set; }
//        //public DateTime PaymentDate { get; set; }
//        //public string PaymentType { get; set; } // e.g., Credit Card, Cash, etc.
//        //public string StudentName { get; set; } // Optional description of the payment
//        //public int LibraryId   { get; set; } // Optional description of the payment
//        //public string LibraryName { get; set; } // Optional description of the payment
//        //public string PaymentId { get; set; } // Optional description of the payment
//        //public DateTime SessionStartDate  { get; set; } // Optional description of the payment
//        //public int Months  { get; set; } // Optional description of the payment
//        //public DateTime DueDate  { get; set; } // Optional description of the payment
//        //public string DaysLeft { get; set; } // Optional description of the payment
//        //public string SheetType { get; set; } // Optional description of the payment

//        public string Tid { get; set; }
//        public int StudentId { get; set; }
//        public string StudentName { get; set; }
//        public int LibraryId { get; set; }
//        public string LibraryName { get; set; }
//        public string PaymentId { get; set; }
//        public DateTime PaymentDate { get; set; }
//        public DateTime SessionStartDate { get; set; }
//        public int Months { get; set; }
//        public DateTime DueDate { get; set; }
//        public int DaysLeft { get; set; }
//        public decimal AmountPaid { get; set; }
//        public string PaymentType { get; set; }
//        public string SheetType { get; set; }
//    }
//    public class PaymentSummaryDto
//    {
//        public int TotalDue { get; set; }
//        public int Overdue { get; set; }
//        public int DueThisWeek { get; set; }
//    }
//}
