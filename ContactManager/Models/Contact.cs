using System.ComponentModel.DataAnnotations;

namespace ContactManager.Models
{
    public class Contact
    {
        public Guid Id { get; set; }

        [Required, MaxLength(14)]
        public string Name { get; set; } = string.Empty;

        public DateOnly DateOfBirth { get; set; }

        public bool Married { get; set; }

        [Required, MaxLength(10)]
        public string Phone { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }
    }
}
