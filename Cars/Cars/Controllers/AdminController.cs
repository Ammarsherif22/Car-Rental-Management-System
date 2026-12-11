using Cars.Data;
using Cars.Models;
using Cars.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cars.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var model = new AdminDashboardViewModel
            {
                TotalCars = await _context.Cars.CountAsync(),
                AvailableCars = await _context.Cars.CountAsync(c => c.Status == CarStatus.Available),
                TotalBookings = await _context.Bookings.CountAsync(),
                PendingPaymentsCount = await _context.Payments.CountAsync(p => p.Status == PaymentStatus.PendingReview),
                TotalRevenue = await _context.Bookings
                    .Where(b => b.Status == BookingStatus.Confirmed || b.Status == BookingStatus.Completed)
                    .SumAsync(b => b.TotalAmount),
                RecentBookings = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.PickupLocation)
                    .OrderByDescending(b => b.CreatedAt)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}