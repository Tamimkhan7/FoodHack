using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class WasteController : Controller
{
    private readonly WasteEstimationService _wasteService;
    private readonly UserManager<ApplicationUser> _userManager;

    public WasteController(WasteEstimationService wasteService, UserManager<ApplicationUser> userManager)
    {
        _wasteService = wasteService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        var result = await _wasteService.CalculateWasteAsync(user.Id);

        return View(result);
    }
}
