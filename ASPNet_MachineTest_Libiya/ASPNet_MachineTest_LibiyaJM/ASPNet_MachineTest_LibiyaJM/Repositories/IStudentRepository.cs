using ASPNet_MachineTest_LibiyaJM.Models;

namespace ASPNet_MachineTest_LibiyaJM.Repositories
{
    public interface IStudentRepository
    {
        Task<Student> AddStudentAsync(Student student);
        Task<Student?> GetByUsernameAsync(string username);
        Task<List<Student>> GetAllAsync();
    }

}
