using GYM_Management_System.Contexts;
using GYM_Management_System.Entities;
using GYM_Management_System.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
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

        public async Task<int> AddAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Add(member);
            return await SaveAsync(ct);
        }
        
        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool trackingStatus = false, CancellationToken ct = default)
        {
            return trackingStatus?
                await _dbContext.Members.FirstOrDefaultAsync(predicate, ct)
                : await _dbContext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct);
                
        }
        
        public Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct = default)
        {
            _dbContext.Members.Remove(member);
            return await SaveAsync(ct);
        }

        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try 
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex) 
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
