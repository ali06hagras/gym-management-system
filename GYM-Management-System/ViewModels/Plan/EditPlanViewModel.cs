using System.ComponentModel.DataAnnotations;

namespace GYM_Management_System.ViewModels.Plan
{
    public class EditPlanViewModel
    {
        [Display(Name = "Name")]
        public string PlanName { get; set; }
        [Required(ErrorMessage = "Description is required!")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Duration is required!")]
        [Range(1,365, ErrorMessage = "Duration must be between 1 and 365 days!")]
        public int DurationDays { get; set; }
        [Required(ErrorMessage = "Price is required!")]
        [Range(0.01, 10000, ErrorMessage = "Price must be between 0.01 and 10000!")]
        public decimal Price { get; set; }
    }
}
