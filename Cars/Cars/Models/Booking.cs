using System.ComponentModel.DataAnnotations;

namespace Cars.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        public string Reference { get; set; } = default!;     // "DR-1024" (unique)

        // FK -> Users
        [Required]
        public string UserId { get; set; } = default!;
        public ApplicationUser User { get; set; } = default!;

        // FK -> Locations
        public int PickupLocationId { get; set; }
        public Location PickupLocation { get; set; } = default!;

        public DateOnly PickupDate { get; set; }
        public TimeOnly PickupTime { get; set; }
        public DateOnly ReturnDate { get; set; }
        public TimeOnly ReturnTime { get; set; }
        public int Days { get; set; }

        // Checkout form (snapshot at booking time)
        [Required, MaxLength(100)] public string ContactName { get; set; } = default!;
        [Required, MaxLength(20)] public string ContactPhone { get; set; } = default!;
        [Required, MaxLength(256)] public string ContactEmail { get; set; } = default!;
        [Required, MaxLength(300)] public string Address { get; set; } = default!;

        public decimal TotalAmount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Pending;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CancelledAt { get; set; }

        public int? ReturnLocationId { get; set; }
        public Location? ReturnLocation { get; set; }

        // Navigation
        public ICollection<BookingItem> Items { get; set; } = new List<BookingItem>(); 
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();    
    }
}