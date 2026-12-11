using Cars.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Cars.ViewModels
{
    public class CarFormViewModel
    {
        public int Id { get; set; }

        [Required, MaxLength(80)]
        public string Name { get; set; } = default!;

        [Required, MaxLength(20)]
        [Display(Name = "Plate Number")]
        public string PlateNumber { get; set; } = default!;

        [Range(2000, 2030)]
        public int Year { get; set; } = DateTime.Now.Year;

        public CarCategory Category { get; set; }

        [Required]
        [Range(100, 50000)]
        [Display(Name = "Price Per Day (EGP)")]
        public decimal PricePerDay { get; set; }

        public Transmission Transmission { get; set; }

        [Range(2, 12)]
        public int Seats { get; set; } = 5;

        public FuelType Fuel { get; set; }

        public CarStatus Status { get; set; } = CarStatus.Available;

        [MaxLength(400)]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Branch / Location")]
        public int LocationId { get; set; }

        // لعرض الصورة الحالية في صفحة التعديل
        public string? ExistingImageUrl { get; set; }

        // لاستقبال ملف الصورة الجديد من الجهاز
        [Display(Name = "Car Image")]
        public IFormFile? ImageFile { get; set; }

        // قائمة الفروع للـ Dropdown
        public IEnumerable<SelectListItem> Locations { get; set; } = new List<SelectListItem>();
    }
}