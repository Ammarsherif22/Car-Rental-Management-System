using Cars.Data;
using Cars.Models;
using Cars.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cars.Controllers
{
    [Authorize]
    public class BookingsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;

        public BookingsController(
            AppDbContext context,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment env)
        {
            _context = context;
            _userManager = userManager;
            _env = env;
        }

        // 1. صفحة إتمام الحجز (Checkout)
        [HttpGet]
        public async Task<IActionResult> Checkout(int carId, DateOnly? pickupDate, DateOnly? returnDate)
        {
            var car = await _context.Cars
                .Include(c => c.Location)
                .FirstOrDefaultAsync(c => c.Id == carId && c.Status == CarStatus.Available);

            if (car == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return Challenge();

            var defaultPickup = pickupDate ?? DateOnly.FromDateTime(DateTime.Today.AddDays(1));
            var defaultReturn = returnDate ?? defaultPickup.AddDays(2);

            var model = new CheckoutViewModel
            {
                CarId = car.Id,
                CarName = $"{car.Name} ({car.Year})",
                CarImageUrl = car.ImageUrl,
                PricePerDay = car.PricePerDay,
                PickupLocationName = $"{car.Location.City} - {car.Location.PickupPoint}",
                ReturnLocationId = car.LocationId,
                PickupDate = defaultPickup,
                ReturnDate = defaultReturn,
                ContactName = user.FullName,
                ContactPhone = user.PhoneNumber ?? "",
                ContactEmail = user.Email ?? "",
                Locations = await GetLocationsSelectListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Checkout(CheckoutViewModel model)
        {
            var car = await _context.Cars
                .Include(c => c.Location)
                .FirstOrDefaultAsync(c => c.Id == model.CarId && c.Status == CarStatus.Available);

            if (car == null) return NotFound();

            if (model.ReturnDate <= model.PickupDate)
            {
                ModelState.AddModelError(nameof(model.ReturnDate), "Return date must be after pickup date.");
            }

            if (model.PickupDate < DateOnly.FromDateTime(DateTime.Today))
            {
                ModelState.AddModelError(nameof(model.PickupDate), "Pickup date cannot be in the past.");
            }

            // التأكد إن العربية مش محجوزة في الفترة دي (منع التعارض)
            bool isOverlap = await _context.BookingItems.AnyAsync(bi =>
                bi.CarId == car.Id &&
                bi.Booking.Status != BookingStatus.Cancelled &&
                bi.Booking.PickupDate <= model.ReturnDate &&
                bi.Booking.ReturnDate >= model.PickupDate);

            if (isOverlap)
            {
                ModelState.AddModelError(string.Empty, "Sorry, this car is already booked during the selected dates.");
            }

            if (!ModelState.IsValid)
            {
                model.CarName = $"{car.Name} ({car.Year})";
                model.CarImageUrl = car.ImageUrl;
                model.PricePerDay = car.PricePerDay;
                model.PickupLocationName = $"{car.Location.City} - {car.Location.PickupPoint}";
                model.Locations = await GetLocationsSelectListAsync();
                return View(model);
            }

            var user = await _userManager.GetUserAsync(User);
            int days = model.ReturnDate.DayNumber - model.PickupDate.DayNumber;
            decimal totalAmount = days * car.PricePerDay;

            // توليد رقم مرجعي فريد مثل DR-4821
            string reference = $"DR-{Random.Shared.Next(1000, 9999)}";
            while (await _context.Bookings.AnyAsync(b => b.Reference == reference))
            {
                reference = $"DR-{Random.Shared.Next(1000, 9999)}";
            }

            var booking = new Booking
            {
                Reference = reference,
                UserId = user!.Id,
                PickupLocationId = car.LocationId,
                ReturnLocationId = model.ReturnLocationId ?? car.LocationId,
                PickupDate = model.PickupDate,
                PickupTime = model.PickupTime,
                ReturnDate = model.ReturnDate,
                ReturnTime = model.ReturnTime,
                Days = days,
                ContactName = model.ContactName,
                ContactPhone = model.ContactPhone,
                ContactEmail = model.ContactEmail,
                Address = model.Address,
                TotalAmount = totalAmount,
                Status = BookingStatus.Pending
            };

            booking.Items.Add(new BookingItem
            {
                CarId = car.Id,
                PricePerDay = car.PricePerDay,
                Subtotal = totalAmount
            });

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            // توجيه العميل مباشرة لرفع إيصال InstaPay
            return RedirectToAction(nameof(UploadReceipt), new { bookingId = booking.Id });
        }

        // 2. صفحة رفع إيصال الدفع (InstaPay)
        [HttpGet]
        public async Task<IActionResult> UploadReceipt(int bookingId)
        {
            var user = await _userManager.GetUserAsync(User);
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == user!.Id);

            if (booking == null) return NotFound();

            var model = new UploadReceiptViewModel
            {
                BookingId = booking.Id,
                BookingReference = booking.Reference,
                TotalAmount = booking.TotalAmount
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadReceipt(UploadReceiptViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == model.BookingId && b.UserId == user!.Id);

            if (booking == null) return NotFound();

            if (!ModelState.IsValid)
            {
                model.BookingReference = booking.Reference;
                model.TotalAmount = booking.TotalAmount;
                return View(model);
            }

            // حفظ صورة الإيصال في wwwroot/uploads/receipts
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "receipts");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(model.ReceiptFile.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await model.ReceiptFile.CopyToAsync(stream);
            }

            var payment = new Payment
            {
                BookingId = booking.Id,
                Method = PaymentMethod.InstaPay,
                Amount = booking.TotalAmount,
                TransactionReference = model.TransactionReference,
                ReceiptPath = $"/uploads/receipts/{uniqueFileName}",
                ReceiptFileName = model.ReceiptFile.FileName,
                ReceiptContentType = model.ReceiptFile.ContentType,
                ReceiptSize = model.ReceiptFile.Length,
                Status = PaymentStatus.PendingReview
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Receipt uploaded successfully! Our team will review it shortly.";
            return RedirectToAction(nameof(MyBookings));
        }

        // 3. صفحة حجوزاتي (My Bookings)
        public async Task<IActionResult> MyBookings()
        {
            var user = await _userManager.GetUserAsync(User);
            var bookings = await _context.Bookings
                .Include(b => b.PickupLocation)
                .Include(b => b.Items)
                    .ThenInclude(i => i.Car)
                .Include(b => b.Payments)
                .Where(b => b.UserId == user!.Id)
                .OrderByDescending(b => b.CreatedAt)
                .ToListAsync();

            return View(bookings);
        }




        // 4. إلغاء الحجز (للحجوزات اللي لسه Pending)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == user!.Id);

            if (booking == null) return NotFound();

            if (booking.Status != BookingStatus.Pending)
            {
                TempData["Success"] = "Only pending bookings can be cancelled.";
                return RedirectToAction(nameof(MyBookings));
            }

            booking.Status = BookingStatus.Cancelled;
            booking.CancelledAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your booking has been cancelled.";
            return RedirectToAction(nameof(MyBookings));
        }
        private async Task<List<SelectListItem>> GetLocationsSelectListAsync()
        {
            return await _context.Locations
                .Where(l => l.IsActive)
                .Select(l => new SelectListItem
                {
                    Value = l.Id.ToString(),
                    Text = $"{l.City} - {l.PickupPoint}"
                })
                .ToListAsync();
        }
    }
}