using System.ComponentModel.DataAnnotations;

namespace LibraryMgmt_2_Api.Dtos
{
    public class DeletePaymentDto
    {
        [Required(ErrorMessage = "ReceiptNumber is required.")]
        [Range(1, int.MaxValue, ErrorMessage = "ReceiptNumber must be a positive number.")]
        public int ReceiptNumber { get; set; }
  // For validation
    }
}
