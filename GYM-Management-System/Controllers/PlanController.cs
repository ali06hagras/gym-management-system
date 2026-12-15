using GYM_Management_System.Contexts;
using GYM_Management_System.Entities;
using GYM_Management_System.Repositories.Classes;
using GYM_Management_System.Repositories.Interfaces;
using GYM_Management_System.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYM_Management_System.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            return View(plans);
        }
        public async Task<IActionResult> Edit(string id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = plan is null ? "Plan not found!" : "Plan is inactive!";
                return RedirectToAction(nameof(Index));
            }
            
            var hasActiveMembers = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if(hasActiveMembers)
            {
                TempData["ErrorMessage"] = "Plan has active members and cannot be edited!";
                return RedirectToAction(nameof(Index));
            }

            var editPlanViewModel = new EditPlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(editPlanViewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(string id, EditPlanViewModel plan, CancellationToken ct = default) 
        {
            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            var planFromDb = await _planRepository.GetByIdAsync(id, ct);

            if (planFromDb is null || !planFromDb.IsActive)
            {
                TempData["ErrorMessage"] = planFromDb is null ? "Plan not found!" : "Plan is inactive!";
                return RedirectToAction(nameof(Index));
            }

            var hasActiveMembers = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (hasActiveMembers)
            {
                TempData["ErrorMessage"] = "Plan has active members and cannot be edited!";
                return RedirectToAction(nameof(Index));
            }

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;

            var updatedRows = await _planRepository.UpdateAsync(ct);

            if (updatedRows > 0)
            {
                TempData["SuccessMessage"] = "Plan updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            
            ModelState.AddModelError(string.Empty, "Failed to edit the plan!");
            return View(plan);
        }
    }
}
