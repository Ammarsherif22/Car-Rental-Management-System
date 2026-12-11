using Microsoft.VisualBasic.FileIO;
using System.ComponentModel.DataAnnotations;

namespace Cars.Models
{
    public class Car
    {
        public int Id { get; set; }

        [Required, MaxLength(80)]
        public string Name { get; set; } = default!;

        [Required, MaxLength(20)]
        public string PlateNumber { get; set; } = default!;   // unique

        public int Year { get; set; }

        public CarCategory Category { get; set; }
        public decimal PricePerDay { get; set; }
        public Transmission Transmission { get; set; }
        public int Seats { get; set; } = 5;
        public FuelType Fuel { get; set; }
        public CarStatus Status { get; set; } = CarStatus.Available;

        [MaxLength(500)]
        public string? ImageUrl { get; set; }

        [MaxLength(400)]
        public string? Description { get; set; }

        public bool IsDeleted { get; set; }                   // soft delete
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // FK -> Locations (where the car is based)
        public int LocationId { get; set; }
        public Location Location { get; set; } = default!;

        // Navigation
        public ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
