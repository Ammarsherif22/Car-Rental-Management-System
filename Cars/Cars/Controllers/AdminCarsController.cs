using Cars.Data;
using Cars.Models;
using Cars.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Cars.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminCarsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public AdminCarsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. عرض كل العربيات
        public async Task<IActionResult> Index()
        {
            var cars = await _context.Cars
                .Include(c => c.Location)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            return View(cars);
        }

        // 2. إضافة عربية جديدة
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var model = new CarFormViewModel
            {
                Locations = await GetLocationsSelectListAsync()
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarFormViewModel model)
        {
            if (await _context.Cars.AnyAsync(c => c.PlateNumber == model.PlateNumber))
            {
                ModelState.AddModelError(nameof(model.PlateNumber), "This plate number already exists.");
            }

            if (!ModelState.IsValid)
            {
                model.Locations = await GetLocationsSelectListAsync();
                return View(model);
            }

            var car = new Car
            {
                Name = model.Name,
                PlateNumber = model.PlateNumber.ToUpper(),
                Year = model.Year,
                Category = model.Category,
                PricePerDay = model.PricePerDay,
                Transmission = model.Transmission,
                Seats = model.Seats,
                Fuel = model.Fuel,
                Status = model.Status,
                Description = model.Description,
                LocationId = model.LocationId,
                ImageUrl = model.ImageFile != null ? await SaveImageAsync(model.ImageFile) : null
            };

            _context.Cars.Add(car);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Car added successfully.";
            return RedirectToAction(nameof(Index));
        }

        // 3. تعديل عربية
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            var model = new CarFormViewModel
            {
                Id = car.Id,
                Name = car.Name,
                PlateNumber = car.PlateNumber,
                Year = car.Year,
                Category = car.Category,
                PricePerDay = car.PricePerDay,
                Transmission = car.Transmission,
                Seats = car.Seats,
                Fuel = car.Fuel,
                Status = car.Status,
                Description = car.Description,
                LocationId = car.LocationId,
                ExistingImageUrl = car.ImageUrl,
                Locations = await GetLocationsSelectListAsync()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarFormViewModel model)
        {
            if (id != model.Id) return NotFound();

            if (await _context.Cars.AnyAsync(c => c.PlateNumber == model.PlateNumber && c.Id != id))
            {
                ModelState.AddModelError(nameof(model.PlateNumber), "This plate number already exists.");
            }

            if (!ModelState.IsValid)
            {
                model.Locations = await GetLocationsSelectListAsync();
                return View(model);
            }

            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            car.Name = model.Name;
            car.PlateNumber = model.PlateNumber.ToUpper();
            car.Year = model.Year;
            car.Category = model.Category;
            car.PricePerDay = model.PricePerDay;
            car.Transmission = model.Transmission;
            car.Seats = model.Seats;
            car.Fuel = model.Fuel;
            car.Status = model.Status;
            car.Description = model.Description;
            car.LocationId = model.LocationId;

            if (model.ImageFile != null)
            {
                car.ImageUrl = await SaveImageAsync(model.ImageFile);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Car updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        // 4. حذف ناعم (Soft Delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var car = await _context.Cars.FindAsync(id);
            if (car == null) return NotFound();

            car.IsDeleted = true;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Car removed successfully.";
            return RedirectToAction(nameof(Index));
        }

        // دوال مساعدة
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

        private async Task<string> SaveImageAsync(IFormFile file)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "cars");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/images/cars/{uniqueFileName}";
        }
    }
}