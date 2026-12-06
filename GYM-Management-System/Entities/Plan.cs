namespace GYM_Management_System.Entities
{
    public class Plan : BaseEntity<string>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> PlanSubscriptions { get; set; } = new HashSet<Membership>();
    }
}
