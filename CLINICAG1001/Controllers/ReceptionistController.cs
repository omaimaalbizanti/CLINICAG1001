using Microsoft.AspNetCore.Mvc;

namespace CLINICAG1001.Controllers
{
    public class ReceptionistController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}
