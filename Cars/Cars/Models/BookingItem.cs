using System.Runtime.ConstrainedExecution;

namespace Cars.Models
{
    public class BookingItem
    {
        public int Id { get; set; }

        // FK -> Bookings
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = default!;

        // FK -> Cars
        public int CarId { get; set; }
        public Car Car { get; set; } = default!;

        public decimal PricePerDay { get; set; }              // snapshot of the price at booking time
        public decimal Subtotal { get; set; }                 // PricePerDay * Booking.Days
    }
}

