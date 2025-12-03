using System.ComponentModel.DataAnnotations;

namespace ASPNet_MachineTest_LibiyaJM.ViewModels
{
    public class RegistrationViewModel
    {
        [Required(ErrorMessage = "First name is required")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [Range(18, 120, ErrorMessage = "Age must be between 18 and 120")]
        public int? Age { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime? Dob { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(15, MinimumLength = 10)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public List<QualificationViewModel> Qualifications { get; set; } = new()
        {
            new QualificationViewModel()
        };
    }
}

