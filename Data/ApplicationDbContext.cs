
using DentalCareManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace DentalCareManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Patient> Patients { get; set; } = null!;

        public DbSet<Dentist> Dentists { get; set; } = null!;

        public DbSet<Appointment> Appointments { get; set; } = null!;

        public DbSet<Treatment> Treatments { get; set; } = null!;
    }
}
