
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace DentalCareManagementSystem.Models
{
    public class Treatment
    {
        public int TreatmentId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        [StringLength(100)]
        public string TreatmentName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(0, 1000000)]
        public decimal Cost { get; set; }

        [Required]
        public DateTime TreatmentDate { get; set; }

        [ValidateNever]
        public Patient Patient { get; set; } = null!;
    }
}
