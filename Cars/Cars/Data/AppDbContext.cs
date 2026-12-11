using Cars.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Cars.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) // Use connection string from appsettings.json
        {
        }

        public DbSet<Car> Cars { get; set; }
        public DbSet<Location> Locations { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingItem> BookingItems { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // سطر أساسي عشان جداول Identity

            // 1. الـ Unique Indexes
            builder.Entity<Booking>()
                .HasIndex(b => b.Reference)
                .IsUnique();

            builder.Entity<Car>()
                .HasIndex(c => c.PlateNumber)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.Entity<Review>()
                .HasIndex(r => new { r.BookingId, r.CarId })
                .IsUnique();

            // 2. دقة الأرقام العشرية (Decimal Precision)
            builder.Entity<Booking>().Property(b => b.TotalAmount).HasPrecision(18, 2);
            builder.Entity<BookingItem>().Property(bi => bi.PricePerDay).HasPrecision(18, 2);
            builder.Entity<BookingItem>().Property(bi => bi.Subtotal).HasPrecision(18, 2);
            builder.Entity<Car>().Property(c => c.PricePerDay).HasPrecision(18, 2);
            builder.Entity<Payment>().Property(p => p.Amount).HasPrecision(18, 2);

            // 3. فلتر تلقائي للعربيات الممسوحة (Soft Delete)
            builder.Entity<Car>().HasQueryFilter(c => !c.IsDeleted);

            // 4. منع مشاكل الـ Multiple Cascade Paths
            builder.Entity<Booking>()
                .HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .HasOne(b => b.PickupLocation)
                .WithMany()
                .HasForeignKey(b => b.PickupLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Booking>()
                .HasOne(b => b.ReturnLocation)
                .WithMany()
                .HasForeignKey(b => b.ReturnLocationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<BookingItem>()
                .HasOne(bi => bi.Car)
                .WithMany(c => c.BookingItems)
                .HasForeignKey(bi => bi.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Payment>()
                .HasOne(p => p.ReviewedByUser)
                .WithMany()
                .HasForeignKey(p => p.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.Car)
                .WithMany(c => c.Reviews)
                .HasForeignKey(r => r.CarId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Review>()
                .HasOne(r => r.Booking)
                .WithMany()
                .HasForeignKey(r => r.BookingId)
                .OnDelete(DeleteBehavior.Restrict);

            // 5. تخزين الـ Enums كنصوص (Strings)
            builder.Entity<Car>().Property(c => c.Category).HasConversion<string>();
            builder.Entity<Car>().Property(c => c.Transmission).HasConversion<string>();
            builder.Entity<Car>().Property(c => c.Fuel).HasConversion<string>();
            builder.Entity<Car>().Property(c => c.Status).HasConversion<string>();
            builder.Entity<Booking>().Property(b => b.Status).HasConversion<string>();
            builder.Entity<Payment>().Property(p => p.Method).HasConversion<string>();
            builder.Entity<Payment>().Property(p => p.Status).HasConversion<string>();
        }
    }
}