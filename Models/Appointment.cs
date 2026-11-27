
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace DentalCareManagementSystem.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public int DentistId { get; set; }

        [Required]
        public DateTime AppointmentDate { get; set; }

        [StringLength(300)]
        public string? Reason { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Scheduled";

        // These properties are navigation properties.
        // They are loaded from the database, not submitted by the form.
        [ValidateNever]
        public Patient Patient { get; set; } = null!;

        [ValidateNever]
        public Dentist Dentist { get; set; } = null!;
    }
}
