using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Settings
{
    public class DoctorAvailability
    {
        public long AvailabilityId { get; set; }
        public Guid? AvailabilityKey { get; set; }

        [Required(ErrorMessage = "Doctor is Required")]
        public long DoctorId { get; set; }

        [Required(ErrorMessage = "Day of Week is Required")]
        [StringLength(20)]
        public string DayOfWeek { get; set; } // Monday, Tuesday, etc.

        [Required(ErrorMessage = "Start Time is Required")]
        [StringLength(20)]
        public string StartTime { get; set; }

        [Required(ErrorMessage = "End Time is Required")]
        [StringLength(20)]
        public string EndTime { get; set; }

        public int SlotDurationMinutes { get; set; } = 30;

        public bool IsAvailable { get; set; } = true;

        public DateTime? EffectiveFrom { get; set; }

        public DateTime? EffectiveTo { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public DateTime? EntryDateTime { get; set; }
        public long? EntryBy { get; set; }
        public DateTime? LastModifyDate { get; set; }
        public long? LastModifyBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public long? DeletedBy { get; set; }
        public string Status { get; set; }

        [NotMapped]
        public int total_row { get; set; } = 0;
    }
}
