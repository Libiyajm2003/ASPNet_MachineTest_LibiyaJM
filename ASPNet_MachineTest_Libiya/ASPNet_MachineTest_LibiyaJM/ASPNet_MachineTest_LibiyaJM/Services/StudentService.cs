using ASPNet_MachineTest_LibiyaJM.Models;
using ASPNet_MachineTest_LibiyaJM.Repositories;
using Microsoft.AspNetCore.Identity;

namespace ASPNet_MachineTest_LibiyaJM.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly IPasswordHasher<Student> _hasher;

        public StudentService(IStudentRepository repo, IPasswordHasher<Student> hasher)
        {
            _repo = repo;
            _hasher = hasher;
        }


        public async Task<Student> RegisterAsync(RegistrationDto dto)
        {
            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Age = dto.Age,
                Dob = dto.Dob,
                Gender = dto.Gender,
                Email = dto.Email,
                Phone = dto.Phone,
                Username = dto.Username,
                Qualifications = dto.Qualifications
            };

            // Auto ID
            var count = (await _repo.GetAllAsync()).Count + 1;
            student.StudentId = "STD" + count.ToString("D4");

            student.PasswordHash = _hasher.HashPassword(student, dto.Password);

            return await _repo.AddStudentAsync(student);
        }



        public async Task<Student?> ValidateLoginAsync(string username, string password)
        {
            var student = await _repo.GetByUsernameAsync(username);
            if (student == null) return null;

            var result = _hasher.VerifyHashedPassword(student, student.PasswordHash, password);

            return result == PasswordVerificationResult.Success ? student : null;
        }


        public async Task<List<Student>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }
    }

}
