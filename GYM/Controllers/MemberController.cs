using GYM.Services;
using GYM.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GYM.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        public IActionResult Index(string? search)
        {
            ViewBag.Search = search;
            var members = _memberService.GetAllMembers(search);
            return View(members);
        }

        public IActionResult Details(int id)
        {
            var member = _memberService.GetMemberDetails(id);
            if (member == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateMemberViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (!_memberService.CreateMember(model, out string errorMessage))
            {
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var model = _memberService.GetMemberForUpdate(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UpdateMemberViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _memberService.UpdateMember(id, model, out string errorMessage);
            if (result == null)
                return NotFound();

            if (result == false)
            {
                ModelState.AddModelError("", errorMessage);
                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var model = _memberService.GetMemberForDelete(id);
            if (model == null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _memberService.DeleteMember(id, out string errorMessage);
            if (result == null)
                return NotFound();

            if (result == false)
            {
                TempData["ErrorMessage"] = errorMessage;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Member deleted successfully.";
            return RedirectToAction(nameof(Index));
        }
    }
}
