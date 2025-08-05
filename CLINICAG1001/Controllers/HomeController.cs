using CLINICAG1001.Data;
using CLINICAG1001.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace G1CLINICA.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View("privacy");
        }

        public IActionResult About()
        {
            return View("about");
        }

        public IActionResult Appointment()
        {
            return View("appointment");
        }

        public IActionResult Contact()
        {
            return View("contact");
        }

        public IActionResult DepartmentDetails()
        {
            return View("department-details");
        }

        public IActionResult Departments()
        {
            return View("departments");
        }

        public IActionResult Doctors()
        {
            return View("doctors");
        }

        public IActionResult Faq()
        {
            return View("faq");
        }

        public IActionResult Gallery()
        {
            return View("gallery");
        }

        public IActionResult ServiceDetails()
        {
            return View("service-details");
        }

        public IActionResult Services()
        {
            return View("services");
        }

        public IActionResult StarterPage()
        {
            return View("starter-page");
        }

        public IActionResult Terms()
        {
            return View("terms");
        }

        public IActionResult Dash()
        {
            return View("dash");
        }

        public IActionResult Testimonials()
        {
            return View("testimonials");
        }
        public IActionResult ClinicDetails()
        {
            return View("ClinicDetails");
        }
        public IActionResult login()
        {
            return View("login");


        }
        public IActionResult Dashboard()
        {
            if (User.IsInRole("Admin"))
                return View("Dashboard_Admin");
            else if (User.IsInRole("Doctor"))
                return View("Dashboard_Doctor");
            else if (User.IsInRole("Receptionist"))
                return View("Dashboard_Receptionist");
            else
                return RedirectToAction("AccessDenied", "Account");
        }

        // ✅ عرض تفاصيل العيادة حسب ID من قاعدة البيانات
        public IActionResult ClinicDetails(int id)
        {
            var clinic = _context.Clinics
                .Include(c => c.Doctors)
                .Include(c => c.Appointments)
                .Include(c => c.MedicalReports)
                .FirstOrDefault(c => c.Clinic_Id == id);

            if (clinic == null)
            {
                return NotFound();
            }

            return View(clinic);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        public IActionResult ClinicsList()
        {
            var clinics = _context.Clinics.ToList();
            return View(clinics);
        }
    }
}
