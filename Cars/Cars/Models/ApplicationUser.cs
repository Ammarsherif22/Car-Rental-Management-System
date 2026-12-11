using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Cars.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = default!;

        [MaxLength(30)]
        public string? DriverLicenseNumber { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
