using Cars.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Cars.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            // Ensure database is up to date
            await context.Database.MigrateAsync(); // MigrateAsync uses connection string from appsettings.json

            // 1. Seed Roles
            string[] roles = { "Admin", "Customer" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // 2. Seed Admin & Sample Customer
            var adminEmail = "admin@cars.com";
            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    PhoneNumber = "01000000000",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
            }

            var customerEmail = "user@cars.com";
            if (await userManager.FindByEmailAsync(customerEmail) == null)
            {
                var customer = new ApplicationUser
                {
                    UserName = customerEmail,
                    Email = customerEmail,
                    FullName = "Ahmed Mohamed",
                    DriverLicenseNumber = "DL-987654321",
                    DateOfBirth = new DateOnly(1995, 5, 15),
                    PhoneNumber = "01111111111",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(customer, "User@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(customer, "Customer");
                }
            }

            // 3. Seed Locations
            if (!await context.Locations.AnyAsync())
            {
                var locations = new List<Location>
                {
                    new Location { City = "Cairo", PickupPoint = "Cairo International Airport - Terminal 3", IsActive = true },
                    new Location { City = "Cairo", PickupPoint = "Nasr City - Abbas El Akkad", IsActive = true },
                    new Location { City = "Giza", PickupPoint = "Sheikh Zayed - Hyper One", IsActive = true },
                    new Location { City = "Alexandria", PickupPoint = "Borg El Arab Airport", IsActive = true }
                };
                await context.Locations.AddRangeAsync(locations);
                await context.SaveChangesAsync();
            }

            // 4. Seed Cars
            if (!await context.Cars.AnyAsync())
            {
                var cairoAirport = await context.Locations.FirstAsync(l => l.City == "Cairo");
                var zayed = await context.Locations.FirstAsync(l => l.City == "Giza");
                var alex = await context.Locations.FirstAsync(l => l.City == "Alexandria");

                var cars = new List<Car>
                {
                    new Car
                    {
                        Name = "Toyota Corolla",
                        PlateNumber = "ABC-1234",
                        Year = 2024,
                        Category = CarCategory.Sedan,
                        PricePerDay = 1500m,
                        Transmission = Transmission.Automatic,
                        Seats = 5,
                        Fuel = FuelType.Petrol,
                        Status = CarStatus.Available,
                        LocationId = cairoAirport.Id,
                        Description = "Fuel-efficient and comfortable sedan, ideal for daily city commutes and business trips.",
                        ImageUrl = "https://images.unsplash.com/photo-1621007947382-bb3c3994e3fb?w=800"
                    },
                    new Car
                    {
                        Name = "Hyundai Tucson",
                        PlateNumber = "XYZ-5678",
                        Year = 2025,
                        Category = CarCategory.SUV,
                        PricePerDay = 2800m,
                        Transmission = Transmission.Automatic,
                        Seats = 5,
                        Fuel = FuelType.Hybrid,
                        Status = CarStatus.Available,
                        LocationId = cairoAirport.Id,
                        Description = "Spacious family SUV equipped with modern safety features and hybrid fuel economy.",
                        ImageUrl = "https://images.unsplash.com/photo-1606664515524-ed2f786a0bd6?w=800"
                    },
                    new Car
                    {
                        Name = "BMW 320i M-Sport",
                        PlateNumber = "MNH-999",
                        Year = 2024,
                        Category = CarCategory.Sports,
                        PricePerDay = 4500m,
                        Transmission = Transmission.Automatic,
                        Seats = 5,
                        Fuel = FuelType.Petrol,
                        Status = CarStatus.Available,
                        LocationId = zayed.Id,
                        Description = "Dynamic performance and luxury interior designed for executives and special occasions.",
                        ImageUrl = "https://images.unsplash.com/photo-1555215695-3004980ad54e?w=800"
                    },
                    new Car
                    {
                        Name = "Kia Sportage",
                        PlateNumber = "KSA-4321",
                        Year = 2024,
                        Category = CarCategory.SUV,
                        PricePerDay = 2600m,
                        Transmission = Transmission.Automatic,
                        Seats = 5,
                        Fuel = FuelType.Petrol,
                        Status = CarStatus.Available,
                        LocationId = alex.Id,
                        Description = "Smooth highway cruiser with generous cargo space, perfect for intercity travel.",
                        ImageUrl = "https://images.unsplash.com/photo-1609521263047-f8f205293f24?w=800"
                    }
                };
                await context.Cars.AddRangeAsync(cars);
                await context.SaveChangesAsync();
            }
        }
    }
}