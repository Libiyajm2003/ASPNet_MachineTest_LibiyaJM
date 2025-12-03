using System.ComponentModel.DataAnnotations;

namespace ASPNet_MachineTest_LibiyaJM.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public string Username { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}

