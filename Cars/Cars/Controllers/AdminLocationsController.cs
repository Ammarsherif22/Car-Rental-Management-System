using Cars.Data;
using Cars.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cars.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminLocationsController : Controller
    {
        private readonly AppDbContext _context;

        public AdminLocationsController(AppDbContext context)
        {
            _context = context;
        }

        // عرض كل الفروع
        public async Task<IActionResult> Index()
        {
            var locations = await _context.Locations
                .Include(l => l.Cars)
                .OrderBy(l => l.City)
                .ToListAsync();

            return View(locations);
        }

        // صفحة إضافة فرع جديد
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Location location)
        {
            if (!ModelState.IsValid)
                return View(location);

            _context.Locations.Add(location);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Location added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // صفحة تعديل فرع
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
                return NotFound();

            return View(location);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Location location)
        {
            if (id != location.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(location);

            _context.Update(location);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Location updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // زرار سريع لتفعيل أو إيقاف الفرع (بدل الحذف عشان الحجوزات القديمة متبوظش)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var location = await _context.Locations.FindAsync(id);
            if (location == null)
                return NotFound();

            location.IsActive = !location.IsActive;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Location status changed to {(location.IsActive ? "Active" : "Inactive")}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
