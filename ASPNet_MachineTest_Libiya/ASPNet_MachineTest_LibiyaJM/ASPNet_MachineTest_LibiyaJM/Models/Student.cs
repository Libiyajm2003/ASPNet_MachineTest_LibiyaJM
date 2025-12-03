namespace ASPNet_MachineTest_LibiyaJM.Models
{
    public class Student
    {
        public int Id { get; set; } // Auto-generated ID
        public string StudentId { get; set; } = string.Empty; // Custom auto number like "STD0001"

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public int Age { get; set; }

        public DateTime Dob { get; set; }
        public string Gender { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;

        // Login
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public List<Qualification> Qualifications { get; set; } = new();
    }

}
