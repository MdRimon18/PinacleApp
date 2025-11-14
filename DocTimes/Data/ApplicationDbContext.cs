using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Domain.Entity.Settings;

namespace DocTimes.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Doctor Booking Entities
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<DoctorAvailability> DoctorAvailabilities { get; set; }
        public DbSet<DoctorService> DoctorServices { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Doctor entity
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(e => e.DoctorId);
                entity.Property(e => e.DoctorKey).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ConsultationFee).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Rating).HasColumnType("decimal(3,2)");
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Configure Patient entity
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(e => e.PatientId);
                entity.Property(e => e.PatientKey).HasDefaultValueSql("NEWID()");
                entity.HasIndex(e => e.Email).IsUnique();
            });

            // Configure Appointment entity
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(e => e.AppointmentId);
                entity.Property(e => e.AppointmentKey).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.ConsultationFee).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => new { e.DoctorId, e.AppointmentDate, e.StartTime });
            });

            // Configure DoctorAvailability entity
            modelBuilder.Entity<DoctorAvailability>(entity =>
            {
                entity.HasKey(e => e.AvailabilityId);
                entity.Property(e => e.AvailabilityKey).HasDefaultValueSql("NEWID()");
                entity.HasIndex(e => new { e.DoctorId, e.DayOfWeek });
            });

            // Configure DoctorService entity
            modelBuilder.Entity<DoctorService>(entity =>
            {
                entity.HasKey(e => e.ServiceId);
                entity.Property(e => e.ServiceKey).HasDefaultValueSql("NEWID()");
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            });
        }
    }
}
