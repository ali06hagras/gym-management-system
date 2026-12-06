using GYM_Management_System.Entities.Enums;

namespace GYM_Management_System.Entities
{
    public class Trainer : Person
    {
        public DateTime HireDate { get; set; }
        public Specialities Speciality { get; set; }

        public ICollection<Session> TrainerSessions { get; set; } = new HashSet<Session>();
    }
}
