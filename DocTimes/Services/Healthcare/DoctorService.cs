using DocTimes.Data;
using Domain.Entity.Settings;
using Microsoft.EntityFrameworkCore;

namespace DocTimes.Services.Healthcare
{
    public class DoctorService
    {
        private readonly ApplicationDbContext _context;

        public DoctorService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Doctor>> GetAllDoctors()
        {
            return await _context.Doctors
                .Where(d => d.Status != "Deleted" && d.IsAvailable)
                .OrderByDescending(d => d.Rating)
                .ToListAsync();
        }

        public async Task<Doctor?> GetDoctorById(long doctorId)
        {
            return await _context.Doctors
                .FirstOrDefaultAsync(d => d.DoctorId == doctorId && d.Status != "Deleted");
        }

        public async Task<Doctor?> GetDoctorByKey(Guid doctorKey)
        {
            return await _context.Doctors
                .FirstOrDefaultAsync(d => d.DoctorKey == doctorKey && d.Status != "Deleted");
        }

        public async Task<IEnumerable<Doctor>> SearchDoctors(string? name = null, string? specialization = null, decimal? minFee = null, decimal? maxFee = null)
        {
            var query = _context.Doctors.Where(d => d.Status != "Deleted" && d.IsAvailable);

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(d => d.DoctorName.Contains(name));
            }

            if (!string.IsNullOrEmpty(specialization))
            {
                query = query.Where(d => d.Specialization.Contains(specialization));
            }

            if (minFee.HasValue)
            {
                query = query.Where(d => d.ConsultationFee >= minFee);
            }

            if (maxFee.HasValue)
            {
                query = query.Where(d => d.ConsultationFee <= maxFee);
            }

            return await query.OrderByDescending(d => d.Rating).ToListAsync();
        }

        public async Task<long> SaveOrUpdate(Doctor doctor)
        {
            try
            {
                if (doctor.DoctorId == 0)
                {
                    // New doctor
                    doctor.DoctorKey = Guid.NewGuid();
                    doctor.EntryDateTime = DateTime.Now;
                    doctor.Status = doctor.Status ?? "Active";

                    _context.Doctors.Add(doctor);
                }
                else
                {
                    // Update existing doctor
                    var existingDoctor = await _context.Doctors.FindAsync(doctor.DoctorId);
                    if (existingDoctor == null)
                        return 0;

                    doctor.LastModifyDate = DateTime.Now;

                    _context.Entry(existingDoctor).CurrentValues.SetValues(doctor);
                }

                await _context.SaveChangesAsync();
                return doctor.DoctorId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while saving doctor: {ex.Message}");
                return 0;
            }
        }

        public async Task<bool> Delete(long doctorId)
        {
            try
            {
                var doctor = await GetDoctorById(doctorId);
                if (doctor == null)
                    return false;

                doctor.DeletedDate = DateTime.Now;
                doctor.Status = "Deleted";

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting doctor: {ex.Message}");
                return false;
            }
        }

        public async Task<IEnumerable<DoctorService>> GetDoctorServices(long doctorId)
        {
            return await _context.DoctorServices
                .Where(s => s.DoctorId == doctorId && s.Status != "Deleted" && s.IsActive)
                .ToListAsync();
        }

        public async Task<IEnumerable<DoctorAvailability>> GetDoctorAvailability(long doctorId)
        {
            return await _context.DoctorAvailabilities
                .Where(a => a.DoctorId == doctorId && a.Status != "Deleted" && a.IsAvailable)
                .ToListAsync();
        }
    }
}
