using System.ComponentModel.DataAnnotations;
using GYM.Models;

namespace GYM.ViewModels
{
    public class MemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public bool HasActiveMembership { get; set; }
    }

    public class MemberDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Gender { get; set; } = string.Empty;
        public string DateOfBirth { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? Photo { get; set; }

        public string? PlanName { get; set; }
        public string MembershipStatus { get; set; } = "No Membership";
        public string? MembershipStartDate { get; set; }
        public string? MembershipEndDate { get; set; }
    }

    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Full name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        [Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid 11-digit Egyptian number (010, 011, 012, 015)")]
        [Display(Name = "Phone")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; } = new DateOnly(1998, 1, 1);

        [Required(ErrorMessage = "Gender is required")]
        [Display(Name = "Gender")]
        public Gender Gender { get; set; } = Gender.Male;

        [Required(ErrorMessage = "Building number is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s-]+$", ErrorMessage = "Letters, numbers and spaces only")]
        [Display(Name = "Building No.")]
        public string BuildingNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Street is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s-]+$", ErrorMessage = "Letters, numbers and spaces only")]
        [Display(Name = "Street")]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s-]+$", ErrorMessage = "Letters, numbers and spaces only")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;
    }

    public class UpdateMemberViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone must be a valid 11-digit Egyptian number (010, 011, 012, 015)")]
        [Display(Name = "Phone")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Building number is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s-]+$", ErrorMessage = "Letters, numbers and spaces only")]
        [Display(Name = "Building No.")]
        public string BuildingNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Street is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s-]+$", ErrorMessage = "Letters, numbers and spaces only")]
        [Display(Name = "Street")]
        public string Street { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        [RegularExpression(@"^[a-zA-Z0-9\s-]+$", ErrorMessage = "Letters, numbers and spaces only")]
        [Display(Name = "City")]
        public string City { get; set; } = string.Empty;
    }

    public class DeleteMemberViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string? ActivePlanName { get; set; }
        public bool HasActiveMembership => !string.IsNullOrWhiteSpace(ActivePlanName);
    }
}
