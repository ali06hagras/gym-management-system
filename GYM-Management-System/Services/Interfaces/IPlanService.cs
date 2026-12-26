using GYM_Management_System.ViewModels.Plan;

namespace GYM_Management_System.Services.Interfaces
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<EditPlanViewModel?> GetPlanByIdAsync(string id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(string id, EditPlanViewModel plan, CancellationToken ct = default);
        Task<bool> TogglePlanStatusAsync(string id, CancellationToken ct = default);
    }
}
