using GYM_Management_System.ViewModels.Member;

namespace GYM_Management_System.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
        Task<DeleteMemberViewModel?> GetMemberToDeleteAsync(int id, CancellationToken ct = default);
        Task<EditMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel createMember, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, EditMemberViewModel editMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
    }
}
