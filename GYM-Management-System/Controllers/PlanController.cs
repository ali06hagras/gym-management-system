using GYM_Management_System.Contexts;
using GYM_Management_System.Entities;
using GYM_Management_System.Repositories.Classes;
using GYM_Management_System.Repositories.Interfaces;
using GYM_Management_System.Services.Interfaces;
using GYM_Management_System.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM_Management_System.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }
        public async Task<IActionResult> Edit(string id, CancellationToken ct = default)
        {
            //var plan = await _planRepository.GetByIdAsync(id, ct);

            //if(plan is null || !plan.IsActive)
            //{
            //    TempData["ErrorMessage"] = plan is null ? "Plan not found!" : "Plan is inactive!";
            //    return RedirectToAction(nameof(Index));
            //}
            
            //var hasActiveMembers = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            //if(hasActiveMembers)
            //{
            //    TempData["ErrorMessage"] = "Plan has active members and cannot be edited!";
            //    return RedirectToAction(nameof(Index));
            //}
            var editPlanViewModel = await _planService.GetPlanByIdAsync(id, ct);

            if(editPlanViewModel is null)
            {
                TempData["ErrorMessage"] = "Plan Cannot be Edited!";
                return RedirectToAction(nameof(Index));
            }

            return View(editPlanViewModel);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(string id, EditPlanViewModel plan, CancellationToken ct = default) 
        {
            //var planFromDb = await _planRepository.GetByIdAsync(id, ct);

            //if (planFromDb is null || !planFromDb.IsActive)
            //{
            //    TempData["ErrorMessage"] = planFromDb is null ? "Plan not found!" : "Plan is inactive!";
            //    return RedirectToAction(nameof(Index));
            //}

            //var hasActiveMembers = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            //if (hasActiveMembers)
            //{
            //    TempData["ErrorMessage"] = "Plan has active members and cannot be edited!";
            //    return RedirectToAction(nameof(Index));
            //}

            //planFromDb.Price = plan.Price;
            //planFromDb.Description = plan.Description;
            //planFromDb.DurationDays = plan.DurationDays;
            //planFromDb.UpdatedAt = DateTime.Now;

            //var updatedRows = await _planRepository.UpdateAsync(ct);
            if (!ModelState.IsValid)
            {
                return View(plan);
            }
            var updateState = await _planService.UpdatePlanAsync(id, plan, ct);
            if (!updateState)
            {
                ModelState.AddModelError(string.Empty, "Failed to edit the plan!");
                return View(plan);
            }

            TempData["SuccessMessage"] = "Plan updated successfully!";
            return RedirectToAction(nameof(Index));
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(string id, CancellationToken ct = default)
        {
            var toggleState = await _planService.TogglePlanStatusAsync(id, ct);
            if (!toggleState)
            {
                TempData["ErrorMessage"] = "Failed to toggle the plan status!";
            }
            else
            {
                TempData["SuccessMessage"] = "Plan status toggled successfully!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
