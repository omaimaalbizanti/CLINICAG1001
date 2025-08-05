using Microsoft.AspNetCore.Mvc;

namespace CLINICAG1001.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
