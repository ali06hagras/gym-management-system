namespace GYM_Management_System.Entities
{
    public class BaseEntity<TId> where TId : notnull
    {
        public TId Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
