using Microsoft.EntityFrameworkCore;

public class ExpirationRiskService
{
    private readonly AppDbContext _context;

    public ExpirationRiskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExpirationRiskResult>> ComputeUserRisksAsync(Guid userId)
    {
        var today = DateTime.UtcNow.Date;

        // load user inventories
        var inventories = await _context.Inventories
            .Where(i => i.UserId == userId)
            .ToListAsync();

        var results = new List<ExpirationRiskResult>();

        foreach (var inv in inventories)
        {
            var days = (inv.ExpiryDate.Date - today).Days;
            if (days < 0) days = 0;

            // consumption count in last 30 days for this item (case-insensitive match)
            var since = today.AddDays(-30);
            var consumptionCount = await _context.FoodLogs
                .Where(f => f.UserId == userId && f.ItemName.ToLower() == inv.FoodItem.ToLower() && f.LogDate >= since)
                .CountAsync();

            // base (0-50) for expiry proximity (only matters if within a week)
            double baseScore = 0;
            if (days <= 7)
            {
                baseScore = ((7.0 - days) / 7.0) * 50.0; // up to 50
                if (baseScore < 0) baseScore = 0;
            }

            // category factor
            int categoryFactor = inv.FoodItem != null ? CategoryFactor(inv.FoodItem, inv) : 0;
            // consumption factor
            int consumptionFactor = 0;
            if (consumptionCount < 3) consumptionFactor = 15;
            else if (consumptionCount < 8) consumptionFactor = 5;
            else consumptionFactor = 0;

            var raw = baseScore + categoryFactor + consumptionFactor;
            var score = (int)Math.Round(Math.Min(100, raw));

            string level = "Low";
            if (score >= 70) level = "High";
            else if (score >= 40) level = "Medium";

            var reasons = new List<string>();
            if (days <= 3) reasons.Add("Expiry within 3 days");
            else if (days <= 7) reasons.Add("Expiry within 7 days");
            if (categoryFactor > 0) reasons.Add($"Category risk ({inv.FoodItem})");
            if (consumptionFactor > 0) reasons.Add("Low recent consumption");

            results.Add(new ExpirationRiskResult
            {
                InventoryId = inv.Id,
                FoodItem = inv.FoodItem,
                Category = inv.FoodItem, // if you have category field use it instead
                Quantity = inv.Quantity,
                DaysToExpiry = (inv.ExpiryDate.Date - today).Days,
                Score = score,
                Level = level,
                Reasons = reasons
            });
        }

        // Sort: High risk first
        return results.OrderByDescending(r => r.Score).ToList();
    }

    private int CategoryFactor(string foodItem, Inventory inv)
    {
        // if you have a dedicated Category field in Inventory, use inv.Category.
        // here we deduce simple mapping by checking foodItem keywords or you can use a Category property.
        var name = foodItem?.ToLower() ?? "";
        if (name.Contains("milk") || name.Contains("cheese") || name.Contains("yogurt")) return 10; // dairy
        if (name.Contains("egg") || name.Contains("chicken") || name.Contains("fish")) return 5; // protein
        if (name.Contains("apple") || name.Contains("banana") || name.Contains("mango")) return 20; // fruit
        if (name.Contains("potato") || name.Contains("tomato") || name.Contains("onion") || name.Contains("carrot")) return 15; // veg
        if (name.Contains("rice") || name.Contains("bread") || name.Contains("dal")) return 2; // grain
        return 5;
    }
}
