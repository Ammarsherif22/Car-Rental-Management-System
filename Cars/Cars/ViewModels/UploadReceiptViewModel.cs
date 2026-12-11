using System.ComponentModel.DataAnnotations;

namespace Cars.ViewModels
{
    public class UploadReceiptViewModel
    {
        public int BookingId { get; set; }
        public string? BookingReference { get; set; }
        public decimal TotalAmount { get; set; }

        [MaxLength(100)]
        [Display(Name = "InstaPay Transaction Reference (Optional)")]
        public string? TransactionReference { get; set; }

        [Required(ErrorMessage = "Please upload the InstaPay receipt screenshot.")]
        [Display(Name = "Receipt Screenshot (JPG, PNG)")]
        public IFormFile ReceiptFile { get; set; } = default!;
    }
}