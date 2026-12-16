using GYM.Services;
using GYM.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GYM.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public IActionResult Index(string? search)
        {
            ViewBag.Search = search;
            var trainers = _trainerService.GetAllTrainers(search);
            return View(trainers);
        }

        public IActionResult Details(int id)
        {
            var trainer = _trainerService.GetTrainerDetails(id);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!_trainerService.CreateTrainer(model, out string errorMessage))
            {
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _trainerService.GetTrainerForUpdate(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UpdateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _trainerService.UpdateTrainer(id, model, out string errorMessage);
            if (result == null)
                return NotFound();

            if (result == false)
            {
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var model = _trainerService.GetTrainerForDelete(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _trainerService.DeleteTrainer(id, out string errorMessage);
            if (result == null)
                return NotFound();

            if (result == false)
            {
                TempData["ErrorMessage"] = errorMessage;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Trainer deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
