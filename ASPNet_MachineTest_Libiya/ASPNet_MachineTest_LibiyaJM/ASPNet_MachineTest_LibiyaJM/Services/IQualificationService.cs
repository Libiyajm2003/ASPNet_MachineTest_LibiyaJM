using ASPNet_MachineTest_LibiyaJM.Models;

namespace ASPNet_MachineTest_LibiyaJM.Services
{
    public interface IQualificationService
    {
        Task<Qualification> AddQualificationAsync(Qualification q);
        Task<List<Qualification>> GetForStudentAsync(int studentId);
    }

}
