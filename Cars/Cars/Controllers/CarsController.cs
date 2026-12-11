using Cars.Data;
using Cars.Models;
using Cars.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cars.Controllers
{
    public class CarsController : Controller
    {
        private readonly AppDbContext _context;

        public CarsController(AppDbContext context)
        {
            _context = context;
        }

        // عرض الأسطول مع الفلترة والبحث بالتاريخ
        public async Task<IActionResult> Index(int? locationId, CarCategory? category, DateOnly? pickupDate, DateOnly? returnDate)
        {
            var query = _context.Cars
                .Include(c => c.Location)
                .Include(c => c.Reviews)
                .Where(c => c.Status == CarStatus.Available)
                .AsQueryable();

            if (locationId.HasValue)
            {
                query = query.Where(c => c.LocationId == locationId.Value);
            }

            if (category.HasValue)
            {
                query = query.Where(c => c.Category == category.Value);
            }

            // استبعاد العربيات المحجوزة في نفس الفترة الزمنية
            if (pickupDate.HasValue && returnDate.HasValue && returnDate >= pickupDate)
            {
                query = query.Where(c => !c.BookingItems.Any(bi =>
                    bi.Booking.Status != BookingStatus.Cancelled &&
                    bi.Booking.PickupDate <= returnDate.Value &&
                    bi.Booking.ReturnDate >= pickupDate.Value));
            }

            var model = new CarCatalogViewModel
            {
                LocationId = locationId,
                Category = category,
                PickupDate = pickupDate,
                ReturnDate = returnDate,
                Cars = await query.OrderBy(c => c.PricePerDay).ToListAsync(),
                Locations = await _context.Locations
                    .Where(l => l.IsActive)
                    .Select(l => new SelectListItem
                    {
                        Value = l.Id.ToString(),
                        Text = $"{l.City} - {l.PickupPoint}"
                    })
                    .ToListAsync()
            };

            return View(model);
        }

        // صفحة تفاصيل العربية + التقييمات
        public async Task<IActionResult> Details(int id, DateOnly? pickupDate, DateOnly? returnDate)
        {
            var car = await _context.Cars
                .Include(c => c.Location)
                .Include(c => c.Reviews)
                    .ThenInclude(r => r.User)
                .FirstOrDefaultAsync(c => c.Id == id && c.Status == CarStatus.Available);

            if (car == null)
                return NotFound();

            ViewBag.PickupDate = pickupDate?.ToString("yyyy-MM-dd");
            ViewBag.ReturnDate = returnDate?.ToString("yyyy-MM-dd");

            return View(car);
        }
    }
}