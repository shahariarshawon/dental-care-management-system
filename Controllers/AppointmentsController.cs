
using DentalCareManagementSystem.Data;
using DentalCareManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DentalCareManagementSystem.Controllers
{
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Load patient and dentist dropdowns
        private async Task LoadDropdowns()
        {
            ViewBag.Patients = new SelectList(
                await _context.Patients.OrderBy(p => p.FullName).ToListAsync(),
                "PatientId",
                "FullName"
            );

            ViewBag.Dentists = new SelectList(
                await _context.Dentists.OrderBy(d => d.FullName).ToListAsync(),
                "DentistId",
                "FullName"
            );
        }

        // Check whether a dentist already has a scheduled appointment
        private async Task<bool> IsDentistBusy(
            int dentistId, DateTime appointmentDate, int? excludeId = null)
        {
            return await _context.Appointments.AnyAsync(a =>
    a.DentistId == dentistId &&
    a.AppointmentDate == appointmentDate &&
    a.Status == "Scheduled" &&
    (!excludeId.HasValue || a.AppointmentId != excludeId.Value));
        }

        // Display all appointments and search
        public async Task<IActionResult> Index(string? searchString)
        {
            var appointments = _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Dentist)
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                appointments = appointments.Where(a =>
                    a.Patient.FullName.Contains(searchString) ||
                    a.Dentist.FullName.Contains(searchString) ||
                    a.Status.Contains(searchString));
            }

            ViewData["CurrentFilter"] = searchString;

            var appointmentList = await appointments
                .OrderBy(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointmentList);
        }

        // Display appointment booking form
        public async Task<IActionResult> Create()
        {
            if (!await _context.Patients.AnyAsync() ||
                !await _context.Dentists.AnyAsync())
            {
                TempData["ErrorMessage"] =
                    "Please register at least one patient and one dentist first.";

                return RedirectToAction("Index", "Patients");
            }

            await LoadDropdowns();

            return View(new Appointment
            {
                AppointmentDate = DateTime.Now
            });
        }

        // Save new appointment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            // Set the default status before checking validation
            appointment.Status = "Scheduled";

            // Remove any validation error caused by the missing Status field
            ModelState.Remove(nameof(Appointment.Status));

            if (appointment.AppointmentDate == default)
            {
                ModelState.AddModelError(
                    "AppointmentDate",
                    "Please select an appointment date and time."
                );
            }

            // Check if user is giving past date and time for appointment
            if (appointment.AppointmentDate != default &&
    appointment.AppointmentDate < DateTime.Now)
            {
                ModelState.AddModelError(
                    "AppointmentDate",
                    "You cannot book an appointment for a previous date or time."
                );
            }

            bool patientExists = await _context.Patients
                .AnyAsync(p => p.PatientId == appointment.PatientId);

            bool dentistExists = await _context.Dentists
                .AnyAsync(d => d.DentistId == appointment.DentistId);

            if (!patientExists)
            {
                ModelState.AddModelError("PatientId", "Please select a valid patient.");
            }

            if (!dentistExists)
            {
                ModelState.AddModelError("DentistId", "Please select a valid dentist.");
            }

            if (dentistExists && appointment.AppointmentDate != default)
            {
                bool isBusy = await IsDentistBusy(
                    appointment.DentistId,
                    appointment.AppointmentDate
                );

                if (isBusy)
                {
                    ModelState.AddModelError(
                        "AppointmentDate",
                        "This dentist already has an appointment at this time."
                    );
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(appointment);
            }

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Appointment booked successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Display appointment edit form
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var appointment = await _context.Appointments.FindAsync(id.Value);

            if (appointment == null)
            {
                return NotFound();
            }

            await LoadDropdowns();

            return View(appointment);
        }

        // Update existing appointment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Appointment appointment)
        {
            if (id != appointment.AppointmentId)
            {
                return NotFound();
            }

            var existingAppointment = await _context.Appointments.FindAsync(id);

            if (existingAppointment == null)
            {
                return NotFound();
            }

            if (appointment.AppointmentDate == default)
            {
                ModelState.AddModelError(
                    "AppointmentDate",
                    "Please select an appointment date and time."
                );
            }

            if (appointment.AppointmentDate != default &&
    appointment.AppointmentDate < DateTime.Now)
            {
                ModelState.AddModelError(
                    "AppointmentDate",
                    "You cannot set an appointment to a previous date or time."
                );
            }

            bool patientExists = await _context.Patients
                .AnyAsync(p => p.PatientId == appointment.PatientId);

            bool dentistExists = await _context.Dentists
                .AnyAsync(d => d.DentistId == appointment.DentistId);

            if (!patientExists)
            {
                ModelState.AddModelError("PatientId", "Please select a valid patient.");
            }

            if (!dentistExists)
            {
                ModelState.AddModelError("DentistId", "Please select a valid dentist.");
            }

            string[] validStatuses = { "Scheduled", "Completed", "Cancelled" };

            if (!validStatuses.Contains(appointment.Status))
            {
                ModelState.AddModelError("Status", "Please select a valid status.");
            }

            if (dentistExists &&
                appointment.Status == "Scheduled" &&
                appointment.AppointmentDate != default)
            {
                bool isBusy = await IsDentistBusy(
                    appointment.DentistId,
                    appointment.AppointmentDate,
                    id
                );

                if (isBusy)
                {
                    ModelState.AddModelError(
                        "AppointmentDate",
                        "This dentist already has an appointment at this time."
                    );
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadDropdowns();
                return View(appointment);
            }

            existingAppointment.PatientId = appointment.PatientId;
            existingAppointment.DentistId = appointment.DentistId;
            existingAppointment.AppointmentDate = appointment.AppointmentDate;
            existingAppointment.Reason = appointment.Reason;
            existingAppointment.Status = appointment.Status;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] =
                "Appointment updated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
