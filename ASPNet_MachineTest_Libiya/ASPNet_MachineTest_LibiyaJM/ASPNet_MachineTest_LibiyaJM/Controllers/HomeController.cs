using Microsoft.AspNetCore.Mvc;

namespace ASPNet_MachineTest_LibiyaJM.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

