using ASPNet_MachineTest_LibiyaJM.Models;

namespace ASPNet_MachineTest_LibiyaJM.Repositories
{
    public interface IQualificationRepository
    {
        Task<Qualification> AddAsync(Qualification q);
        Task<List<Qualification>> GetByStudentIdAsync(int studentId);
    }

}
