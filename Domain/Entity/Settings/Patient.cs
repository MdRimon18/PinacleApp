using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Settings
{
    public class Patient
    {
        public long PatientId { get; set; }
        public Guid? PatientKey { get; set; }

        [Required(ErrorMessage = "Patient Name is Required")]
        [StringLength(100, ErrorMessage = "Patient Name cannot exceed 100 characters")]
        public string PatientName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile Number is Required")]
        [StringLength(20, ErrorMessage = "Mobile Number cannot exceed 20 characters")]
        public string MobileNo { get; set; }

        public DateTime? DateOfBirth { get; set; }

        [StringLength(10)]
        public string Gender { get; set; }

        [StringLength(15)]
        public string BloodGroup { get; set; }

        [StringLength(500)]
        public string Address { get; set; }

        [StringLength(100)]
        public string City { get; set; }

        [StringLength(100)]
        public string State { get; set; }

        public long? CountryId { get; set; }

        [StringLength(20)]
        public string PostalCode { get; set; }

        [StringLength(100)]
        public string EmergencyContactName { get; set; }

        [StringLength(20)]
        public string EmergencyContactPhone { get; set; }

        [StringLength(1000)]
        public string MedicalHistory { get; set; }

        [StringLength(500)]
        public string Allergies { get; set; }

        [StringLength(500)]
        public string CurrentMedications { get; set; }

        [StringLength(500)]
        public string PatientImgLink { get; set; }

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
