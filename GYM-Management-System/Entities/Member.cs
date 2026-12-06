namespace GYM_Management_System.Entities
{
    public class Member : Person
    {
        public string? Photo { get; set; } // photo path/url  ---> soon will remove ? 

        public ICollection<Membership> MemberSubscriptions { get; set; } = new HashSet<Membership>();
    }
}
