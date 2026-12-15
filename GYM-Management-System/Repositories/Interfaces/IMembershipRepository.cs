using GYM_Management_System.Entities;
using System.Linq.Expressions;

namespace GYM_Management_System.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
