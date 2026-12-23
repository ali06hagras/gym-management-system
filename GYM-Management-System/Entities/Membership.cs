using System.ComponentModel.DataAnnotations.Schema;

namespace GYM_Management_System.Entities
{
    // Junction Table
    public class Membership : BaseEntity<int> // Surrogate key 
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string PlanId { get; set; }
        public Plan MembershipPlan { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }

        public string MembershipStatus => DateTime.UtcNow < StartDate ? "Upcoming" : (DateTime.UtcNow > EndDate ? "Expired" : "Active");
    }
}
