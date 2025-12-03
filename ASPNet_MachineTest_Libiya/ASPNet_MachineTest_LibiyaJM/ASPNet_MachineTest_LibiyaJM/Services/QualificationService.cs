using ASPNet_MachineTest_LibiyaJM.Models;
using ASPNet_MachineTest_LibiyaJM.Repositories;

namespace ASPNet_MachineTest_LibiyaJM.Services
{
    public class QualificationService : IQualificationService
    {
        private readonly IQualificationRepository _repo;

        public QualificationService(IQualificationRepository repo)
        {
            _repo = repo;
        }

        public Task<Qualification> AddQualificationAsync(Qualification q)
        {
            return _repo.AddAsync(q);
        }

        public Task<List<Qualification>> GetForStudentAsync(int studentId)
        {
            return _repo.GetByStudentIdAsync(studentId);
        }
    }

}
