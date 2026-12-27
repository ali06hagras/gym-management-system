using GYM_Management_System.Entities.Enums;
using System.ComponentModel.DataAnnotations;

namespace GYM_Management_System.ViewModels.Member
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(60,MinimumLength = 2, ErrorMessage = "Name must be between 2 and 60 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email must be less than 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid email address format")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [StringLength(11, ErrorMessage = "Phone must be exactly 11 characters")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone can only contain digits and must start with 010, 011, 012, or 015 and be 11 digits long")]
        [DataType(DataType.PhoneNumber)]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Gender is Required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building number is required")]
        [Range(1, 9000, ErrorMessage = "Building number must be between 1 and 9000")]
        [Display(Name = "Building No.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is required")]
        [StringLength(150,MinimumLength =2, ErrorMessage = "Street must be between 2 and 150 characters")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Street can only contain letters, numbers, and spaces")]
        public string Street { get; set; }

        [Required(ErrorMessage = "City is required")]
        [StringLength(100,MinimumLength =2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters and spaces")]
        public string City { get; set; }
    }
}
