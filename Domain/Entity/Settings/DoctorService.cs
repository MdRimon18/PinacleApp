using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entity.Settings
{
    public class DoctorService
    {
        public long ServiceId { get; set; }
        public Guid? ServiceKey { get; set; }

        public long? DoctorId { get; set; }

        [Required(ErrorMessage = "Service Name is Required")]
        [StringLength(200, ErrorMessage = "Service Name cannot exceed 200 characters")]
        public string ServiceName { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        public int DurationMinutes { get; set; }

        [Required(ErrorMessage = "Price is Required")]
        public decimal Price { get; set; }

        public bool IsActive { get; set; } = true;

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
