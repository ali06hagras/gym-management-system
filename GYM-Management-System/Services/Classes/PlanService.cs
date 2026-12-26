using GYM_Management_System.Repositories.Classes;
using GYM_Management_System.Repositories.Interfaces;
using GYM_Management_System.Services.Interfaces;
using GYM_Management_System.ViewModels.Plan;

namespace GYM_Management_System.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).ToList();
            return planViewModels;
        }

        public async Task<EditPlanViewModel?> GetPlanByIdAsync(string id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;

            if (await HasActiveMembersAsync(id, ct)) return null;

            var editPlanViewModel = new EditPlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return editPlanViewModel;
        }


        public async Task<bool> UpdatePlanAsync(string id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planFromDb = await _planRepository.GetByIdAsync(id, ct);

            if (planFromDb is null || !planFromDb.IsActive) return false;

            if (await HasActiveMembersAsync(id, ct)) return false;

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
        public async Task<bool> TogglePlanStatusAsync(string id, CancellationToken ct = default)
        {
            var planFromDb = await _planRepository.GetByIdAsync(id, ct);
            if (planFromDb is null) return false;

            if (await HasActiveMembersAsync(id, ct)) return false;

            planFromDb.IsActive = !planFromDb.IsActive;
            planFromDb.UpdatedAt = DateTime.Now;

            return await _planRepository.UpdateAsync(ct) > 0;
        }
        private async Task<bool> HasActiveMembersAsync(string id, CancellationToken ct = default)
        {
            return await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
        }
    }
}
