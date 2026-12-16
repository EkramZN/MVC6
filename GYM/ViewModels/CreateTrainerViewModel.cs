using System.ComponentModel.DataAnnotations;
using GYM.Models;

namespace GYM.ViewModels
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, MinimumLength = 2)]
        [Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be 11 digits starting with 010, 011, 012, or 015")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Specialty is required")]
        public TrainerSpecialty Specialty { get; set; }

        [Required(ErrorMessage = "Building number is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        [Display(Name = "Building No.")]
        public string BuildingNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Street is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = "Letters, numbers and spaces only")]
        public string City { get; set; } = string.Empty;
    }
}
