using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize]
public class ExpirationController : Controller
{
    private readonly ExpirationRiskService _riskService;
    private readonly UserManager<ApplicationUser> _userManager;

    public ExpirationController(ExpirationRiskService riskService, UserManager<ApplicationUser> userManager)
    {
        _riskService = riskService;
        _userManager = userManager;
    }

    // View page
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var model = await _riskService.ComputeUserRisksAsync(user.Id);
        return View(model); // view will accept List<ExpirationRiskResult>
    }

    // JSON API (for dashboard heatmap or ajax)
    [HttpGet]
    public async Task<IActionResult> GetRisksJson()
    {
        var user = await _userManager.GetUserAsync(User);
        var risks = await _riskService.ComputeUserRisksAsync(user.Id);
        return Json(risks);
    }
}
