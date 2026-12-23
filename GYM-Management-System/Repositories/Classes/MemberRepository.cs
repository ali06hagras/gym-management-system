using GYM_Management_System.Contexts;
using GYM_Management_System.Entities;
using GYM_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace GYM_Management_System.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdDetailedAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking()
                                           .Include(m => m.MemberSubscriptions
                                                          .Where(ms => ms.MemberId == id && ms.EndDate > DateTime.UtcNow)
                                                          .OrderByDescending(ms => ms.StartDate).Take(1))
                                           .ThenInclude(ms => ms.MembershipPlan)
                                           .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
