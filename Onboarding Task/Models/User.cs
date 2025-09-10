namespace Onboarding_Task.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public class User
    {
        
        [Key]
        public string? Id { get; set; } 

        // Arabic names
        [Required(ErrorMessage = "First name in Arabic is required")]
        [MaxLength(50)]
        public string ArFirst { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? ArSecond { get; set; }

        [MaxLength(50)]
        public string? ArMiddle { get; set; }

        [MaxLength(50)]
        public string? ArLast { get; set; }

        // English names
        [MaxLength(50)]
        public string? EnFirst { get; set; }

        [MaxLength(50)]
        public string? EnSecond { get; set; }

        [MaxLength(50)]
        public string? EnMiddle { get; set; }

        [MaxLength(50)]
        public string? EnLast { get; set; }

        // Contact
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country code is required")]
        [MaxLength(3, ErrorMessage = "Country code must be 3 characters (ISO Alpha-3)")]
        public string CountryCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Invalid phone number")]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [Required(ErrorMessage = "National ID is required")]
        [MaxLength(20)]
        public string NationalId { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? JobNumber { get; set; }

        [Required(ErrorMessage = "Gender is required")]
        public string? Gender { get; set; }

        [Required(ErrorMessage = "Marital status is required")]
        public string? MaritalStatus { get; set; }

        [MaxLength(200)]
        public string? AddressAr { get; set; }

        [MaxLength(200)]
        public string? AddressEn { get; set; }
    }

  



}
