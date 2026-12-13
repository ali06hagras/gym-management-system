using GYM_Management_System.Contexts;
using GYM_Management_System.Entities;
using GYM_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GYM_Management_System.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            return await _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }
    }
}
