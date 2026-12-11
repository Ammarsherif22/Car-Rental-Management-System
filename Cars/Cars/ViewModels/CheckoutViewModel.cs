using Cars.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Cars.ViewModels
{
    public class CheckoutViewModel
    {
        public int CarId { get; set; }
        public string? CarName { get; set; }
        public string? CarImageUrl { get; set; }
        public decimal PricePerDay { get; set; }
        public string? PickupLocationName { get; set; }

        [Display(Name = "Return Location")]
        public int? ReturnLocationId { get; set; }
        public List<SelectListItem> Locations { get; set; } = new();

        [Required]
        [Display(Name = "Pickup Date")]
        public DateOnly PickupDate { get; set; }

        [Required]
        [Display(Name = "Pickup Time")]
        public TimeOnly PickupTime { get; set; } = new TimeOnly(10, 0);

        [Required]
        [Display(Name = "Return Date")]
        public DateOnly ReturnDate { get; set; }

        [Required]
        [Display(Name = "Return Time")]
        public TimeOnly ReturnTime { get; set; } = new TimeOnly(10, 0);

        [Required, MaxLength(100)]
        [Display(Name = "Full Name")]
        public string ContactName { get; set; } = default!;

        [Required, MaxLength(20)]
        [Display(Name = "Phone Number")]
        public string ContactPhone { get; set; } = default!;

        [Required, EmailAddress, MaxLength(256)]
        [Display(Name = "Email Address")]
        public string ContactEmail { get; set; } = default!;

        [Required, MaxLength(300)]
        [Display(Name = "Residential Address")]
        public string Address { get; set; } = default!;
    }
}