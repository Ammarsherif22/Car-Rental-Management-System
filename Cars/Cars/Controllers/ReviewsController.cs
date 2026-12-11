using Cars.Data;
using Cars.Models;
using Cars.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cars.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Create(int bookingId, int carId)
        {
            var user = await _userManager.GetUserAsync(User);
            var booking = await _context.Bookings
                .Include(b => b.Items)
                    .ThenInclude(i => i.Car)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == user!.Id);

            if (booking == null || booking.Status != BookingStatus.Completed)
                return BadRequest("You can only review completed bookings.");

            var item = booking.Items.FirstOrDefault(i => i.CarId == carId);
            if (item == null) return NotFound();

            bool alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.BookingId == bookingId && r.CarId == carId);

            if (alreadyReviewed)
            {
                TempData["Success"] = "You have already reviewed this car for this booking.";
                return RedirectToAction("MyBookings", "Bookings");
            }

            var model = new ReviewFormViewModel
            {
                BookingId = booking.Id,
                CarId = item.CarId,
                CarName = item.Car.Name,
                BookingReference = booking.Reference
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ReviewFormViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var booking = await _context.Bookings
                .Include(b => b.Items)
                .FirstOrDefaultAsync(b => b.Id == model.BookingId && b.UserId == user!.Id);

            if (booking == null || booking.Status != BookingStatus.Completed)
                return BadRequest();

            if (!booking.Items.Any(i => i.CarId == model.CarId))
                return NotFound();

            bool alreadyReviewed = await _context.Reviews
                .AnyAsync(r => r.BookingId == model.BookingId && r.CarId == model.CarId);

            if (alreadyReviewed)
                return RedirectToAction("MyBookings", "Bookings");

            if (!ModelState.IsValid)
                return View(model);

            var review = new Review
            {
                BookingId = model.BookingId,
                CarId = model.CarId,
                UserId = user!.Id,
                Rating = model.Rating,
                Comment = model.Comment
            };

            _context.Reviews.Add(review);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Thank you! Your review has been submitted.";
            return RedirectToAction("MyBookings", "Bookings");
        }
    }
}