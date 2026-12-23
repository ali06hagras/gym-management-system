using GYM_Management_System.Repositories.Interfaces;
using GYM_Management_System.Services.Interfaces;
using GYM_Management_System.ViewModels;

namespace GYM_Management_System.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var membersViewModel = members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString(),
                Photo = m.Photo
            });
            return membersViewModel;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdDetailedAsync(id, ct);
            if (member is null) return null;

            var memberDetailsViewModel = new MemberDetailsViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.City}",
                DateOfBirth = member.DOB.ToString("dd/MM/yyyy"),
                PlanName = member.MemberSubscriptions.FirstOrDefault()?.MembershipPlan?.Name,
                MembershipStartDate = member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToString("dd/MM/yyyy"),
                MembershipEndDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToString("dd/MM/yyyy"),
                MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.MembershipStatus
            };

            return memberDetailsViewModel;
        }
    }
}
