using Cars.Models;

namespace Cars.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalCars { get; set; }
        public int AvailableCars { get; set; }
        public int TotalBookings { get; set; }
        public int PendingPaymentsCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<Booking> RecentBookings { get; set; } = new();
    }
}