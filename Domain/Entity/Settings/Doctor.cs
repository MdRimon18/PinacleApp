using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Settings
{
    public class Doctor
    {
        public long DoctorId { get; set; }
        public Guid? DoctorKey { get; set; }

        [Required(ErrorMessage = "Doctor Name is Required")]
        [StringLength(100, ErrorMessage = "Doctor Name cannot exceed 100 characters")]
        public string DoctorName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile Number is Required")]
        [StringLength(20, ErrorMessage = "Mobile Number cannot exceed 20 characters")]
        public string MobileNo { get; set; }

        public long? SpecializationId { get; set; }

        [StringLength(500)]
        public string Specialization { get; set; }

        [StringLength(1000)]
        public string Qualifications { get; set; }

        [StringLength(2000)]
        public string Biography { get; set; }

        public int? ExperienceYears { get; set; }

        [StringLength(200)]
        public string ClinicName { get; set; }

        [StringLength(500)]
        public string ClinicAddress { get; set; }

        public decimal? ConsultationFee { get; set; }

        public decimal? Rating { get; set; }

        public int? TotalReviews { get; set; }

        [StringLength(500)]
        public string DoctorImgLink { get; set; }

        public string AvailableDays { get; set; } // JSON or comma-separated days

        [StringLength(50)]
        public string StartTime { get; set; }

        [StringLength(50)]
        public string EndTime { get; set; }

        public int? SlotDurationMinutes { get; set; }

        public bool IsAvailable { get; set; } = true;

        public long? UserId { get; set; } // Link to User account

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
        public string ImageData { get; set; }
    }
}
