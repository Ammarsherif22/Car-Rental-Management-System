using System.ComponentModel.DataAnnotations;
using System.Runtime.ConstrainedExecution;

namespace Cars.Models
{
    public class Location
    {
        public int Id { get; set; }

        [Required, MaxLength(60)]
        public string City { get; set; } = default!;          // "Cairo"

        [MaxLength(120)]
        public string? PickupPoint { get; set; }              // "Cairo Intl Airport"

        public bool IsActive { get; set; } = true;

        // Navigation
        public ICollection<Car> Cars { get; set; } = new List<Car>();
    }
}
