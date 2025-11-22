using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class ConsumptionPatternController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ConsumptionPatternController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Unauthorized();

        DateTime today = DateTime.UtcNow.Date;

        // Fetch all logs
        var logs = await _context.FoodLogs
            .Where(f => f.UserId == user.Id)
            .ToListAsync();

        // Day-wise consumption
        var dayPattern = Enum.GetValues(typeof(DayOfWeek))
            .Cast<DayOfWeek>()
            .ToDictionary(
                d => d.ToString(),
                d => logs.Where(f => f.LogDate.DayOfWeek == d).Sum(f => f.Quantity)
            );

        // Category-wise consumption
        var categoryPattern = logs
            .GroupBy(f => f.Category)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(f => f.Quantity)
            );

        // Risky foods
        var riskyFoods = await _context.Inventories
            .Where(i => i.UserId == user.Id &&
                        i.ExpiryDate >= today.AddDays(3) &&
                        i.ExpiryDate <= today.AddDays(7))
            .Select(i => new RiskyFoodViewModel
            {
                FoodName = i.FoodItem,
                Quantity = i.Quantity,
                DaysToExpiry = (i.ExpiryDate - today).Days
            })
            .ToListAsync();

        var vm = new ConsumptionPatternViewModel
        {
            DayPattern = dayPattern,
            CategoryPattern = categoryPattern,
            RiskyFoods = riskyFoods
        };

        return View(vm);
    }
}

// ViewModels
public class ConsumptionPatternViewModel
{
    public Dictionary<string, int> DayPattern { get; set; }
    public Dictionary<string, int> CategoryPattern { get; set; }
    public List<RiskyFoodViewModel> RiskyFoods { get; set; }
}

public class RiskyFoodViewModel
{
    public string FoodName { get; set; } = "";
    public int Quantity { get; set; }
    public int DaysToExpiry { get; set; }
}
