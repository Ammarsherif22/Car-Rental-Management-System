using Cars.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cars.Controllers
{
    public class LocationsController : Controller
    {
        private readonly AppDbContext _context;

        public LocationsController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var activeLocations = await _context.Locations
                .Include(l => l.Cars)
                .Where(l => l.IsActive)
                .OrderBy(l => l.City)
                .ToListAsync();

            return View(activeLocations);
        }
    }
}