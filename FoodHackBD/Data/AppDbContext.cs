using FoodHackBD.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    public DbSet<FoodLog> FoodLogs { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<FoodItem> FoodItem { get; set; }
    public DbSet<Resource> Resource { get; set; }
    public DbSet<Upload> Uploads { get; set; }



    public static class InventorySeeder
    {
        public static async Task SeedAsync(AppDbContext context, Guid userId)
        {
            if (!await context.Inventories.AnyAsync(i => i.UserId == userId))
            {
                var items = new List<Inventory>
            {
                new Inventory { FoodItem = "Rice", Quantity = 50, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(6), UserId = userId },
                new Inventory { FoodItem = "Oil", Quantity = 20, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(12), UserId = userId },
                new Inventory { FoodItem = "Sugar", Quantity = 30, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddYears(1), UserId = userId },
                new Inventory { FoodItem = "Salt", Quantity = 15, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddYears(2), UserId = userId },
                new Inventory { FoodItem = "Flour", Quantity = 25, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(9), UserId = userId },
                new Inventory { FoodItem = "Milk", Quantity = 40, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddDays(10), UserId = userId },
                new Inventory { FoodItem = "Eggs", Quantity = 300, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddDays(14), UserId = userId },
                new Inventory { FoodItem = "Chicken", Quantity = 50, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddDays(7), UserId = userId },
                new Inventory { FoodItem = "Beef", Quantity = 40, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddDays(7), UserId = userId },
                new Inventory { FoodItem = "Fish", Quantity = 60, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddDays(5), UserId = userId },
                new Inventory { FoodItem = "Tomato", Quantity = 80, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddDays(7), UserId = userId },
                new Inventory { FoodItem = "Potato", Quantity = 100, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(1), UserId = userId },
                new Inventory { FoodItem = "Onion", Quantity = 70, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(1), UserId = userId },
                new Inventory { FoodItem = "Garlic", Quantity = 10, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(6), UserId = userId },
                new Inventory { FoodItem = "Ginger", Quantity = 12, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(6), UserId = userId },
                new Inventory { FoodItem = "Carrot", Quantity = 25, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(2), UserId = userId },
                new Inventory { FoodItem = "Cabbage", Quantity = 30, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(2), UserId = userId },
                new Inventory { FoodItem = "Spinach", Quantity = 20, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddDays(10), UserId = userId },
                new Inventory { FoodItem = "Lentils", Quantity = 50, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(12), UserId = userId },
                new Inventory { FoodItem = "Chili", Quantity = 5, AddedDate = DateTime.UtcNow, ExpiryDate = DateTime.UtcNow.AddMonths(6), UserId = userId }
            };

                await context.Inventories.AddRangeAsync(items);
                await context.SaveChangesAsync();
            }
        }
    }


}
