using System.ComponentModel.DataAnnotations;

namespace ASPNet_MachineTest_LibiyaJM.ViewModels
{
    public class QualificationViewModel
    {
        [Required(ErrorMessage = "Course name is required")]
        public string CourseName { get; set; } = string.Empty;

        [Required(ErrorMessage = "University is required")]
        public string University { get; set; } = string.Empty;

        [Required(ErrorMessage = "Year is required")]
        [Range(1900, 2100, ErrorMessage = "Year must be valid")]
        public int? YearOfPassing { get; set; }

        [Required(ErrorMessage = "Percentage is required")]
        [Range(0, 100, ErrorMessage = "Percentage must be between 0 and 100")]
        public decimal? Percentage { get; set; }
    }
}

