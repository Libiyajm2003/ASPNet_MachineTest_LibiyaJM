using ASPNet_MachineTest_LibiyaJM.Database;
using ASPNet_MachineTest_LibiyaJM.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPNet_MachineTest_LibiyaJM.Repositories
{
    public class QualificationRepository : IQualificationRepository
    {
        private readonly AppDbContext _context;

        public QualificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Qualification> AddAsync(Qualification q)
        {
            _context.Qualifications.Add(q);
            await _context.SaveChangesAsync();
            return q;
        }

        public async Task<List<Qualification>> GetByStudentIdAsync(int studentId)
        {
            return await _context.Qualifications
                .Where(x => x.StudentId == studentId)
                .ToListAsync();
        }
    }

}
