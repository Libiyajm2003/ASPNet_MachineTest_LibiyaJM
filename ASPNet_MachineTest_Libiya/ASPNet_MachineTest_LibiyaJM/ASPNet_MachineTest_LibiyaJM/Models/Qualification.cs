using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASPNet_MachineTest_LibiyaJM.Models
{
    public class Qualification
    {
        public int Id { get; set; }
        [Required]
        public string CourseName { get; set; } = string.Empty;
        [Required]
        public string University { get; set; } = string.Empty;
        [Range(1900, 2100)]
        public int YearOfPassing { get; set; }
        [Range(0, 100)]
        [Column(TypeName = "decimal(5,2)")]
        public decimal Percentage { get; set; }

        public int StudentId { get; set; }
        public Student? Student { get; set; }
    }

}
