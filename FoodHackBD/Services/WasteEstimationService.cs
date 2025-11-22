using FoodHackBD.Models;
using Microsoft.EntityFrameworkCore;

public class WasteEstimationService
{
    private readonly AppDbContext _context;

    public WasteEstimationService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<WasteEstimateResult> CalculateWasteAsync(Guid userId)
    {
        var today = DateTime.UtcNow;

        // Items that expired this week
        var expiredThisWeek = await _context.Inventories
            .Where(i => i.UserId == userId)
            .Where(i => i.ExpiryDate < today)
            .Where(i => i.ExpiryDate >= today.AddDays(-7))
            .ToListAsync();

        // Items expired this month
        var expiredThisMonth = await _context.Inventories
            .Where(i => i.UserId == userId)
            .Where(i => i.ExpiryDate < today)
            .Where(i => i.ExpiryDate >= today.AddDays(-30))
            .ToListAsync();

        decimal weeklyWaste = expiredThisWeek.Count * 1.5m;       // dummy loss = 1.5$
        decimal monthlyWaste = expiredThisMonth.Count * 1.5m;     // dummy loss

        // Community average (dummy values)
        decimal communityAvg = 4.2m;

        var result = new WasteEstimateResult
        {
            WeeklyWasteMoney = weeklyWaste,
            MonthlyWasteMoney = monthlyWaste,
            CommunityAverage = communityAvg,
            StatusMessage = weeklyWaste > communityAvg
                                ? "You wasted more than the community average."
                                : "Great! You're below community waste levels."
        };

        return result;
    }
}
