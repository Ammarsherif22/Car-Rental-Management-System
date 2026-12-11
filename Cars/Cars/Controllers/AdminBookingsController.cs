using Cars.Data;
using Cars.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cars.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminBookingsController : Controller
    {
        private readonly AppDbContext _context;

        public AdminBookingsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(BookingStatus? status)
        {
            var query = _context.Bookings
                .Include(b => b.PickupLocation)
                .Include(b => b.ReturnLocation)
                .Include(b => b.Items)
                    .ThenInclude(i => i.Car)
                .AsQueryable();

            if (status.HasValue)
            {
                query = query.Where(b => b.Status == status.Value);
            }

            var bookings = await query
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            ViewBag.SelectedStatus = status;
            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, BookingStatus status)
        {
            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            if (!IsValidTransition(booking.Status, status))
            {
                TempData["Error"] = $"A {booking.Status} booking cannot be changed to {status}.";
                return RedirectToAction(nameof(Index));
            }

            booking.Status = status;

            if (status == BookingStatus.Cancelled)
            {
                booking.CancelledAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Booking {booking.Reference} status updated to {status}.";
            return RedirectToAction(nameof(Index));
        }

        // الانتقالات المسموحة بين حالات الحجز
        private static bool IsValidTransition(BookingStatus from, BookingStatus to)
        {
            return from switch
            {
                BookingStatus.Pending => to == BookingStatus.Cancelled,
                BookingStatus.Confirmed => to == BookingStatus.Completed || to == BookingStatus.Cancelled,
                _ => false
            };
        }
    }
}