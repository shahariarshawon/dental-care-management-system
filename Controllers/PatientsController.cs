
using DentalCareManagementSystem.Data;
using DentalCareManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DentalCareManagementSystem.Controllers
{
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display all patients and search patients
        public async Task<IActionResult> Index(string? searchString)
        {
            var patients = _context.Patients.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                patients = patients.Where(p =>
                    p.FullName.Contains(searchString) ||
                    p.Phone.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            var patientList = await patients
                .OrderBy(p => p.FullName)
                .ToListAsync();

            return View(patientList);
        }

        // Display patient registration form
        public IActionResult Create()
        {
            return View();
        }

        // Save new patient
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Patient patient)
        {
            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            _context.Patients.Add(patient);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Patient registered successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display patient edit form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FindAsync(id.Value);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // Update existing patient
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Patient patient)
        {
            if (id != patient.PatientId)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(patient);
            }

            var existingPatient = await _context.Patients.FindAsync(id);

            if (existingPatient == null)
            {
                return NotFound();
            }

            existingPatient.FullName = patient.FullName;
            existingPatient.Phone = patient.Phone;
            existingPatient.Email = patient.Email;
            existingPatient.DateOfBirth = patient.DateOfBirth;
            existingPatient.Address = patient.Address;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Patient updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display patient deletion confirmation
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FindAsync(id.Value);

            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // Delete patient
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patient = await _context.Patients.FindAsync(id);

            if (patient == null)
            {
                return NotFound();
            }

            bool hasAppointments = await _context.Appointments
                .AnyAsync(a => a.PatientId == id);

            bool hasTreatments = await _context.Treatments
                .AnyAsync(t => t.PatientId == id);

            if (hasAppointments || hasTreatments)
            {
                TempData["ErrorMessage"] =
                    "This patient has appointment or treatment records and cannot be deleted.";

                return RedirectToAction(nameof(Index));
            }

            _context.Patients.Remove(patient);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Patient deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
