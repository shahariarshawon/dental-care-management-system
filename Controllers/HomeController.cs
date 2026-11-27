
using DentalCareManagementSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalCareManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalPatients = await _context.Patients.CountAsync();

            ViewBag.TotalDentists = await _context.Dentists.CountAsync();

            ViewBag.TotalAppointments =
                await _context.Appointments.CountAsync();

            ViewBag.TotalTreatments =
                await _context.Treatments.CountAsync();

            ViewBag.TotalRevenue =
                await _context.Treatments.SumAsync(t => (decimal?)t.Cost) ?? 0;

            ViewBag.TodayAppointments = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Dentist)
                .Where(a => a.AppointmentDate.Date == DateTime.Today)
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();

            ViewBag.RecentTreatments = await _context.Treatments
                .Include(t => t.Patient)
                .OrderByDescending(t => t.TreatmentDate)
                .Take(5)
                .ToListAsync();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
