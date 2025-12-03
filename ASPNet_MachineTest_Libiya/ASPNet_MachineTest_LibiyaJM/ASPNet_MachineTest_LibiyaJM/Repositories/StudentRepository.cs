using ASPNet_MachineTest_LibiyaJM.Database;
using ASPNet_MachineTest_LibiyaJM.Models;
using Microsoft.EntityFrameworkCore;

namespace ASPNet_MachineTest_LibiyaJM.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly AppDbContext _context;

        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Student> AddStudentAsync(Student student)
        {
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<Student?> GetByUsernameAsync(string username)
        {
            return await _context.Students
                .Include(s => s.Qualifications)
                .FirstOrDefaultAsync(x => x.Username == username);
        }

        public async Task<List<Student>> GetAllAsync()
        {
            return await _context.Students
                .Include(s => s.Qualifications)
                .ToListAsync();
        }
    }

}
