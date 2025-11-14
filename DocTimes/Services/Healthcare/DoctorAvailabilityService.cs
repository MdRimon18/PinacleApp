using DocTimes.Data;
using Domain.Entity.Settings;
using Microsoft.EntityFrameworkCore;

namespace DocTimes.Services.Healthcare
{
    public class DoctorAvailabilityService
    {
        private readonly ApplicationDbContext _context;

        public DoctorAvailabilityService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DoctorAvailability>> GetDoctorAvailability(long doctorId)
        {
            return await _context.DoctorAvailabilities
                .Where(a => a.DoctorId == doctorId && a.Status != "Deleted")
                .OrderBy(a => a.DayOfWeek)
                .ToListAsync();
        }

        public async Task<DoctorAvailability?> GetAvailabilityById(long availabilityId)
        {
            return await _context.DoctorAvailabilities
                .FirstOrDefaultAsync(a => a.AvailabilityId == availabilityId && a.Status != "Deleted");
        }

        public async Task<DoctorAvailability?> GetAvailabilityByDay(long doctorId, string dayOfWeek)
        {
            return await _context.DoctorAvailabilities
                .FirstOrDefaultAsync(a => a.DoctorId == doctorId
                    && a.DayOfWeek == dayOfWeek
                    && a.Status != "Deleted"
                    && a.IsAvailable);
        }

        public async Task<long> SaveOrUpdate(DoctorAvailability availability)
        {
            try
            {
                if (availability.AvailabilityId == 0)
                {
                    // New availability
                    availability.AvailabilityKey = Guid.NewGuid();
                    availability.EntryDateTime = DateTime.Now;
                    availability.Status = availability.Status ?? "Active";

                    _context.DoctorAvailabilities.Add(availability);
                }
                else
                {
                    // Update existing availability
                    var existingAvailability = await _context.DoctorAvailabilities.FindAsync(availability.AvailabilityId);
                    if (existingAvailability == null)
                        return 0;

                    availability.LastModifyDate = DateTime.Now;

                    _context.Entry(existingAvailability).CurrentValues.SetValues(availability);
                }

                await _context.SaveChangesAsync();
                return availability.AvailabilityId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while saving availability: {ex.Message}");
                return 0;
            }
        }

        public async Task<bool> SetWeeklySchedule(long doctorId, List<DoctorAvailability> weeklySchedule)
        {
            try
            {
                // Delete existing schedule
                var existingSchedule = await _context.DoctorAvailabilities
                    .Where(a => a.DoctorId == doctorId)
                    .ToListAsync();

                foreach (var schedule in existingSchedule)
                {
                    schedule.Status = "Deleted";
                    schedule.DeletedDate = DateTime.Now;
                }

                // Add new schedule
                foreach (var availability in weeklySchedule)
                {
                    availability.DoctorId = doctorId;
                    availability.AvailabilityKey = Guid.NewGuid();
                    availability.EntryDateTime = DateTime.Now;
                    availability.Status = "Active";

                    _context.DoctorAvailabilities.Add(availability);
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while setting weekly schedule: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Delete(long availabilityId)
        {
            try
            {
                var availability = await GetAvailabilityById(availabilityId);
                if (availability == null)
                    return false;

                availability.DeletedDate = DateTime.Now;
                availability.Status = "Deleted";

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting availability: {ex.Message}");
                return false;
            }
        }
    }
}
