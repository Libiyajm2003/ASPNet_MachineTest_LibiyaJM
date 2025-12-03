using ASPNet_MachineTest_LibiyaJM.Models;
using ASPNet_MachineTest_LibiyaJM.Services;
using ASPNet_MachineTest_LibiyaJM.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ASPNet_MachineTest_LibiyaJM.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegistrationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegistrationViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                if (viewModel.Qualifications == null || !viewModel.Qualifications.Any())
                {
                    viewModel.Qualifications = new List<QualificationViewModel>
                    {
                        new QualificationViewModel()
                    };
                }

                return View(viewModel);
            }

            var dto = new RegistrationDto
            {
                FirstName = viewModel.FirstName,
                LastName = viewModel.LastName,
                Age = viewModel.Age ?? 0,
                Dob = viewModel.Dob ?? DateTime.UtcNow,
                Gender = viewModel.Gender,
                Email = viewModel.Email,
                Phone = viewModel.Phone,
                Username = viewModel.Username,
                Password = viewModel.Password,
                Qualifications = viewModel.Qualifications?
                    .Where(q => !string.IsNullOrWhiteSpace(q.CourseName))
                    .Select(q => new Qualification
                    {
                        CourseName = q.CourseName,
                        University = q.University,
                        YearOfPassing = q.YearOfPassing ?? 0,
                        Percentage = q.Percentage ?? 0
                    }).ToList() ?? new List<Qualification>()
            };

            await _studentService.RegisterAsync(dto);
            TempData["Success"] = "Registration completed successfully. Please login.";
            return RedirectToAction("Login", "Account");
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetInt32("StudentId") == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var students = await _studentService.GetAllAsync();
            return View(students);
        }
    }
}

