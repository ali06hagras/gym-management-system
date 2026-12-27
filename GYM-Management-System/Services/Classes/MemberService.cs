using GYM_Management_System.Entities;
using GYM_Management_System.Repositories.Interfaces;
using GYM_Management_System.Services.Interfaces;
using GYM_Management_System.ViewModels.Member;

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
        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            if(await _memberRepository.AnyAsync(m => m.Email == createMember.Email, ct)) return false;
            if(await _memberRepository.AnyAsync(m => m.Phone == createMember.Phone, ct)) return false;

            var member = new Member()
            {
                Name = createMember.Name,
                Email = createMember.Email,
                Phone = createMember.Phone,
                DOB = createMember.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                Gender = createMember.Gender,
                Address = new Address()
                {
                    BuildingNumber = createMember.BuildingNumber,
                    Street = createMember.Street,
                    City = createMember.City
                }
            };

            return await _memberRepository.AddAsync(member, ct) > 0;
        }

        public async Task<EditMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true,ct);
            if (member is null) return null;
            
            var editMemberViewModel = new EditMemberViewModel()
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                BuildingNumber = member.Address.BuildingNumber,
                Street = member.Address.Street,
                City = member.Address.City
            };

            return editMemberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, EditMemberViewModel editMember, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if (member is null) return false;

            if(await _memberRepository.AnyAsync(m => m.Email == editMember.Email && m.Id != id, ct)) return false;
            if(await _memberRepository.AnyAsync(m => m.Phone == editMember.Phone && m.Id != id, ct)) return false;

            member.Email = editMember.Email;
            member.Phone = editMember.Phone;
            member.Address.BuildingNumber = editMember.BuildingNumber;
            member.Address.Street = editMember.Street;
            member.Address.City = editMember.City;

            return await _memberRepository.UpdateAsync(ct) > 0;
        }

        public async Task<DeleteMemberViewModel?> GetMemberToDeleteAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdDetailedAsync(id, ct);
            if (member is null) return null;
            
            return new DeleteMemberViewModel()
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                PlanName = member.MemberSubscriptions.FirstOrDefault()?.MembershipPlan?.Name,
                MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.MembershipStatus
            };
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetByIdDetailedAsync(id, ct);

            if (member is null) return false;
            if (member.MemberSubscriptions.Any()) return false;

            return await _memberRepository.DeleteAsync(member, ct) > 0;
        }
    }
}
