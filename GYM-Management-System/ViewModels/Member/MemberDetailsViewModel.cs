namespace GYM_Management_System.ViewModels.Member
{
    public class MemberDetailsViewModel : MemberViewModel
    {
        public string DateOfBirth { get; set; }
        public string Address { get; set; }

        //Plan Details
        public string? PlanName { get; set; }
        public string? MembershipStatus { get; set; }
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }
}
