using ASPNet_MachineTest_LibiyaJM.Models;

namespace ASPNet_MachineTest_LibiyaJM.Services
{
    public interface IStudentService
    {
        Task<Student> RegisterAsync(RegistrationDto dto);
        Task<Student?> ValidateLoginAsync(string username, string password);
        Task<List<Student>> GetAllAsync();
    }

}
