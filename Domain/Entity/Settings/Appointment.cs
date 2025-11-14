using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Settings
{
    public class Appointment
    {
        public long AppointmentId { get; set; }
        public Guid? AppointmentKey { get; set; }

        [Required(ErrorMessage = "Doctor is Required")]
        public long DoctorId { get; set; }

        public long? PatientId { get; set; }

        [Required(ErrorMessage = "Patient Name is Required")]
        [StringLength(100, ErrorMessage = "Patient Name cannot exceed 100 characters")]
        public string PatientName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string PatientEmail { get; set; }

        [StringLength(20)]
        public string PatientPhone { get; set; }

        [Required(ErrorMessage = "Appointment Date is Required")]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Start Time is Required")]
        [StringLength(20)]
        public string StartTime { get; set; }

        [Required(ErrorMessage = "End Time is Required")]
        [StringLength(20)]
        public string EndTime { get; set; }

        public int DurationMinutes { get; set; }

        public long? ServiceId { get; set; }

        [StringLength(100)]
        public string ServiceType { get; set; }

        [StringLength(1000)]
        public string Reason { get; set; }

        [StringLength(50)]
        public string TimeZone { get; set; }

        [Required]
        [StringLength(50)]
        public string AppointmentStatus { get; set; } // Pending, Confirmed, Completed, Cancelled

        public decimal? ConsultationFee { get; set; }

        public bool IsPaid { get; set; } = false;

        public DateTime? ConfirmedDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        public DateTime? CancelledDate { get; set; }

        [StringLength(500)]
        public string CancellationReason { get; set; }

        [StringLength(2000)]
        public string Notes { get; set; }

        public long? PrescriptionId { get; set; }

        public DateTime? EntryDateTime { get; set; }
        public long? EntryBy { get; set; }
        public DateTime? LastModifyDate { get; set; }
        public long? LastModifyBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public long? DeletedBy { get; set; }
        public string Status { get; set; }

        [NotMapped]
        public int total_row { get; set; } = 0;

        [NotMapped]
        public string DoctorName { get; set; }

        [NotMapped]
        public string DoctorSpecialization { get; set; }
    }
}
