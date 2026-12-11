using System.ComponentModel.DataAnnotations;

namespace Cars.ViewModels
{
    public class ReviewFormViewModel
    {
        public int BookingId { get; set; }
        public int CarId { get; set; }
        public string? CarName { get; set; }
        public string? BookingReference { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Please select a rating between 1 and 5.")]
        public int Rating { get; set; } = 5;

        [MaxLength(600)]
        [Display(Name = "Your Review (Optional)")]
        public string? Comment { get; set; }
    }
}