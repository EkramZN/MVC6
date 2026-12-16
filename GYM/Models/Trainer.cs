using System.ComponentModel.DataAnnotations;

namespace GYM.Models
{
    public class Trainer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(120)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        public Gender Gender { get; set; }

        public DateOnly DateOfBirth { get; set; }

        public TrainerSpecialty Specialty { get; set; }

        public Address Address { get; set; } = new Address();

        public DateOnly HireDate { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<TrainingSession> Sessions { get; set; } = new List<TrainingSession>();
    }
}
