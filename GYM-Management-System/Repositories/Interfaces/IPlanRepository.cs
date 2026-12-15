using GYM_Management_System.Entities;

namespace GYM_Management_System.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default);
        Task<Plan?> GetByIdAsync(string id, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct);
    }
}
