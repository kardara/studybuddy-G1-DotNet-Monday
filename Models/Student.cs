using System;
using System.ComponentModel.DataAnnotations;

namespace STUDYBUDDY.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Nationality { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        [Required, Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        public string Program { get; set; } = string.Empty;

        [Range(1, 4)]
        public int AcademicYear { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
    }
}