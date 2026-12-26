using System.ComponentModel.DataAnnotations;

namespace GYM_Management_System.ViewModels.Plan
{
    public class PlanViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
