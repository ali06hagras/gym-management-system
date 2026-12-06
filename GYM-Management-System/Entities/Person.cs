using GYM_Management_System.Entities.Enums;

namespace GYM_Management_System.Entities
{
    public class Person : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Address Address { get; set; }
        public DateTime DOB { get; set; }
        public Gender Gender { get; set; }
    }
}
