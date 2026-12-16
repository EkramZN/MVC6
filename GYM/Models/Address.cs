using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace GYM.Models
{
    [Owned]
    public class Address
    {
        [Required]
        [StringLength(20)]
        public string BuildingNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Street { get; set; } = string.Empty;

        [Required]
        [StringLength(60)]
        public string City { get; set; } = string.Empty;
    }
}
