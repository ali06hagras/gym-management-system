
using GYM_Management_System.Entities;

namespace GYM_Management_System.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);
        Task<Member?> GetByIdDetailedAsync(int id, CancellationToken ct = default);
    }
}
