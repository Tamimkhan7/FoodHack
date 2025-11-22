using FoodHackBD.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class SDGController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public SDGController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        // 1️⃣ Waste Score Calculation
        decimal previousWaste = await CalculateWaste(DateTime.UtcNow.AddMonths(-2), DateTime.UtcNow.AddMonths(-1), user.Id);
        decimal currentWaste = await CalculateWaste(DateTime.UtcNow.AddMonths(-1), DateTime.UtcNow, user.Id);

        decimal wasteScore = 0;
        if (previousWaste == 0)
            wasteScore = 40;
        else
        {
            var ratio = (previousWaste - currentWaste) / previousWaste;
            wasteScore = Math.Clamp(ratio * 40, 0, 40);
        }

        // 2️⃣ Healthy Score Calculation (Fruit & Vegetable)
        var healthyCount = await _context.FoodLogs
            .Where(f => f.UserId == user.Id)
            .CountAsync(f => f.Category == "Fruit" || f.Category == "Vegetable");

        var totalLogs = await _context.FoodLogs
            .Where(f => f.UserId == user.Id)
            .CountAsync();

        decimal healthyScore = 0;
        if (totalLogs > 0)
            healthyScore = (decimal)healthyCount / totalLogs * 30;

        // 3️⃣ Nutrient Score (simple approximation)
        decimal nutrientScore = await CalculateNutrientScore(user.Id);

        // Total SDG Score
        decimal totalScore = Math.Round(wasteScore + healthyScore + nutrientScore, 2);

        var vm = new SDGImpactScoreViewModel
        {
            WasteScore = Math.Round(wasteScore, 2),
            HealthyScore = Math.Round(healthyScore, 2),
            NutrientScore = Math.Round(nutrientScore, 2),
            PreviousWaste = previousWaste,
            CurrentWaste = currentWaste,
            TotalHealthyItems = healthyCount,
            TotalLoggedItems = totalLogs
        };

        // এখানে TotalScore বদলে FinalScore ব্যবহার হবে view এ
        return View(vm);

    }

    // ✅ Waste Calculation WITHOUT FK
    private async Task<decimal> CalculateWaste(DateTime from, DateTime to, Guid userId)
    {
        var expiredItems = await _context.Inventories
            .Where(i => i.UserId == userId)
            .Where(i => i.ExpiryDate >= from && i.ExpiryDate < to)
            .ToListAsync();

        decimal totalWaste = 0;

        foreach (var item in expiredItems)
        {
            // FoodItemName stored in Inventory.FoodItem (string)
            var cost = await _context.FoodItem
                .Where(f => f.Name == item.FoodItem)
                .Select(f => f.Cost)
                .FirstOrDefaultAsync();

            totalWaste += cost * item.Quantity;
        }

        return totalWaste;
    }

    // ✅ Nutrient Score approximation (Protein & Fiber not in DB, simplified)
    private async Task<decimal> CalculateNutrientScore(Guid userId)
    {
        var logs = await _context.FoodLogs
            .Where(f => f.UserId == userId)
            .ToListAsync();

        if (logs.Count == 0)
            return 15; // default baseline

        // Simple heuristic: Fruits & Vegetables count as "balanced"
        int balanced = logs.Count(f => f.Category == "Fruit" || f.Category == "Vegetable");

        var percent = (decimal)balanced / logs.Count;
        return Math.Clamp(percent * 30, 10, 30);
    }
}
