using Cars.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Cars.ViewModels
{
    public class CarCatalogViewModel
    {
        // الفلاتر
        public int? LocationId { get; set; }
        public CarCategory? Category { get; set; }
        public DateOnly? PickupDate { get; set; }
        public DateOnly? ReturnDate { get; set; }

        // النتائج والقوائم
        public List<Car> Cars { get; set; } = new();
        public List<SelectListItem> Locations { get; set; } = new();
    }
}