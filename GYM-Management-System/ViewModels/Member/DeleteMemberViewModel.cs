namespace GYM_Management_System.ViewModels.Member
{
    public class DeleteMemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        //Plan Details
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
    }
}
