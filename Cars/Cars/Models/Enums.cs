namespace Cars.Models
{
    public enum CarCategory { Sedan, SUV, Sports }
    public enum Transmission { Automatic, Manual }
    public enum FuelType { Petrol, Diesel, Hybrid, Electric }
    public enum CarStatus { Available, Rented, Maintenance }
    public enum BookingStatus { Pending, Confirmed, Completed, Cancelled }
    public enum PaymentMethod { InstaPay }
    public enum PaymentStatus { PendingReview, Approved, Rejected }
}