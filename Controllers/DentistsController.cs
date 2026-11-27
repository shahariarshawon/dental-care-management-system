
using DentalCareManagementSystem.Data;
using DentalCareManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalCareManagementSystem.Controllers
{
    public class DentistsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DentistsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all dentists and search dentists
        public async Task<IActionResult> Index(string? searchString)
        {
            var dentists = _context.Dentists.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                dentists = dentists.Where(d =>
                    d.FullName.Contains(searchString) ||
                    d.Specialization.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            var dentistList = await dentists
                .OrderBy(d => d.FullName)
                .ToListAsync();

            return View(dentistList);
        }

        // Display dentist registration form
        public IActionResult Create()
        {
            return View();
        }

        // Save new dentist
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Dentist dentist)
        {
            if (!ModelState.IsValid)
            {
                return View(dentist);
            }

            _context.Dentists.Add(dentist);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Dentist added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display dentist edit form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dentist = await _context.Dentists.FindAsync(id.Value);

            if (dentist == null)
            {
                return NotFound();
            }

            return View(dentist);
        }

        // Update existing dentist
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Dentist dentist)
        {
            if (id != dentist.DentistId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(dentist);
            }

            var existingDentist = await _context.Dentists.FindAsync(id);

            if (existingDentist == null)
            {
                return NotFound();
            }

            existingDentist.FullName = dentist.FullName;
            existingDentist.Specialization = dentist.Specialization;
            existingDentist.Phone = dentist.Phone;
            existingDentist.Email = dentist.Email;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Dentist updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display dentist deletion confirmation
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dentist = await _context.Dentists.FindAsync(id.Value);

            if (dentist == null)
            {
                return NotFound();
            }

            return View(dentist);
        }

        // Delete dentist
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dentist = await _context.Dentists.FindAsync(id);

            if (dentist == null)
            {
                return NotFound();
            }

            bool hasAppointments = await _context.Appointments
                .AnyAsync(a => a.DentistId == id);

            if (hasAppointments)
            {
                TempData["ErrorMessage"] =
                    "This dentist has appointment records and cannot be deleted.";

                return RedirectToAction(nameof(Index));
            }

            _context.Dentists.Remove(dentist);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Dentist deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
