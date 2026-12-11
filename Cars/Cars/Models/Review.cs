using System.ComponentModel.DataAnnotations;
using System.Runtime.ConstrainedExecution;

namespace Cars.Models
{
    public class Review
    {
        public int Id { get; set; }

        // FK -> Users
        [Required]
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        // FK -> Cars
        public int CarId { get; set; }
        public Car Car { get; set; } = default!;

        public int Rating { get; set; }                       // 1..5

        [MaxLength(500)]
        public string? Comment { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = default!;
    }
}
