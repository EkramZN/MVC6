using System.ComponentModel.DataAnnotations;

namespace GYM.ViewModels
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdatePlanViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Plan name is required")]
        [StringLength(80, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100,000 EGP")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Duration is required")]
        [Display(Name = "Duration (days)")]
        [Range(1, 365, ErrorMessage = "Duration must be 1 - 365 days")]
        public int DurationDays { get; set; }

        [StringLength(300)]
        public string? Description { get; set; }
    }
}
