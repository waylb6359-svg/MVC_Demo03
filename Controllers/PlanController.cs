using Microsoft.AspNetCore.Mvc;
using MVC_Demo03.Models;
using MVC_Demo03.Repositories;
using MVC_Demo03.ViewModels.Plans;

namespace MVC_Demo03.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Plans";
            var plans = _planRepository.GetAll().Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).ToList();
            return View(plans);
        }

        [HttpGet]
        public JsonResult ActivePlans()
        {
            var plans = _planRepository.GetAll().Where(p => p.IsActive).Select(p => new { p.Id, p.Name, p.Price, p.DurationDays }).ToList();
            return Json(plans);
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var plan = _planRepository.GetById(id);
            if (plan == null || !plan.IsActive)
            {
                return NotFound();
            }
            ViewData["Title"] = "Edit plan";
            ViewBag.MaxDays = 365;
            ViewBag.PlanId = plan.Id;
            return View(new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
        {
            var plan = _planRepository.GetById(id);
            if (plan == null || !plan.IsActive)
            {
                return NotFound();
            }
            model.PlanName = plan.Name;
            ViewData["Title"] = "Edit plan";
            ViewBag.MaxDays = 365;
            ViewBag.PlanId = plan.Id;
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            _planRepository.Update(new Plan
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = model.Description,
                DurationDays = model.DurationDays,
                Price = model.Price
            });
            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleStatus(int id)
        {
            if (_planRepository.GetById(id) == null)
            {
                return NotFound();
            }
            _planRepository.ToggleStatus(id);
            TempData["SuccessMessage"] = "Plan status updated.";
            return RedirectToAction(nameof(Index));
        }
    }
}



