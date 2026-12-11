using System.ComponentModel.DataAnnotations;

namespace Cars.Models
{
    public class Payment
    {
        public int Id { get; set; }

        // FK -> Bookings (1:1)
        public int BookingId { get; set; }
        public Booking Booking { get; set; } = default!;

        public PaymentMethod Method { get; set; } = PaymentMethod.InstaPay;
        public decimal Amount { get; set; }

        [MaxLength(100)]
        public string? TransactionReference { get; set; }     // optional

        // The image itself lives on disk / blob storage; the DB keeps only the path
        [Required, MaxLength(500)] public string ReceiptPath { get; set; } = default!;
        [Required, MaxLength(255)] public string ReceiptFileName { get; set; } = default!;
        [Required, MaxLength(50)] public string ReceiptContentType { get; set; } = default!;
        public long ReceiptSize { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.PendingReview;

        [MaxLength(300)]
        public string? RejectionReason { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ReviewedAt { get; set; }
        public string? ReviewedByUserId { get; set; }         // the admin who reviewed it

        public ApplicationUser? ReviewedByUser { get; set; }
    }
}
