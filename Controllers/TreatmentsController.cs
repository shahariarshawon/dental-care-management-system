
using DentalCareManagementSystem.Data;
using DentalCareManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DentalCareManagementSystem.Controllers
{
    public class TreatmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TreatmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Load patient dropdown
        private async Task LoadPatients()
        {
            ViewBag.Patients = new SelectList(
                await _context.Patients
                    .OrderBy(p => p.FullName)
                    .ToListAsync(),
                "PatientId",
                "FullName"
            );
        }

        // Display all treatments and search
        public async Task<IActionResult> Index(string? searchString)
        {
            var treatments = _context.Treatments
                .Include(t => t.Patient)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                treatments = treatments.Where(t =>
                    t.Patient.FullName.Contains(searchString) ||
                    t.TreatmentName.Contains(searchString)
                );
            }

            ViewData["CurrentFilter"] = searchString;

            var treatmentList = await treatments
                .OrderByDescending(t => t.TreatmentDate)
                .ToListAsync();

            return View(treatmentList);
        }

        // Display treatment form
        public async Task<IActionResult> Create()
        {
            if (!await _context.Patients.AnyAsync())
            {
                TempData["ErrorMessage"] =
                    "Please register a patient before adding a treatment.";

                return RedirectToAction("Index", "Patients");
            }

            await LoadPatients();

            return View(new Treatment
            {
                TreatmentDate = DateTime.Today
            });
        }

        // Save new treatment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Treatment treatment)
        {
            bool patientExists = await _context.Patients
                .AnyAsync(p => p.PatientId == treatment.PatientId);

            if (!patientExists)
            {
                ModelState.AddModelError(
                    "PatientId",
                    "Please select a valid patient."
                );
            }

            if (treatment.TreatmentDate == default)
            {
                ModelState.AddModelError(
                    "TreatmentDate",
                    "Please select a treatment date."
                );
            }

            if (treatment.TreatmentDate != default &&
                treatment.TreatmentDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "TreatmentDate",
                    "You cannot select a previous date."
                );
            }

            if (!ModelState.IsValid)
            {
                await LoadPatients();
                return View(treatment);
            }

            _context.Treatments.Add(treatment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Treatment added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display edit form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var treatment = await _context.Treatments
                .FindAsync(id.Value);

            if (treatment == null)
                return NotFound();

            await LoadPatients();

            return View(treatment);
        }

        // Update treatment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, Treatment treatment)
        {
            if (id != treatment.TreatmentId)
                return NotFound();

            var existingTreatment = await _context.Treatments
                .FindAsync(id);

            if (existingTreatment == null)
                return NotFound();

            bool patientExists = await _context.Patients
                .AnyAsync(p => p.PatientId == treatment.PatientId);

            if (!patientExists)
            {
                ModelState.AddModelError(
                    "PatientId",
                    "Please select a valid patient."
                );
            }

            if (treatment.TreatmentDate == default)
            {
                ModelState.AddModelError(
                    "TreatmentDate",
                    "Please select a treatment date."
                );
            }

            if (treatment.TreatmentDate != default &&
                treatment.TreatmentDate.Date < DateTime.Today)
            {
                ModelState.AddModelError(
                    "TreatmentDate",
                    "You cannot select a previous date."
                );
            }

            if (!ModelState.IsValid)
            {
                await LoadPatients();
                return View(treatment);
            }

            existingTreatment.PatientId = treatment.PatientId;
            existingTreatment.TreatmentName = treatment.TreatmentName;
            existingTreatment.Description = treatment.Description;
            existingTreatment.Cost = treatment.Cost;
            existingTreatment.TreatmentDate = treatment.TreatmentDate;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Treatment updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display delete confirmation
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var treatment = await _context.Treatments
                .Include(t => t.Patient)
                .FirstOrDefaultAsync(t => t.TreatmentId == id);

            if (treatment == null)
                return NotFound();

            return View(treatment);
        }

        // Delete treatment
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var treatment = await _context.Treatments
                .FindAsync(id);

            if (treatment == null)
                return NotFound();

            _context.Treatments.Remove(treatment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Treatment deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
