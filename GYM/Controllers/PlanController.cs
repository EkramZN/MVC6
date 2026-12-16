using GYM.Services;
using Microsoft.AspNetCore.Mvc;

namespace GYM.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public IActionResult Index()
        {
            var plans = _planService.GetAllPlans();
            return View(plans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            var result = _planService.ToggleStatus(id);
            if (result == null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "Plan status updated successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
