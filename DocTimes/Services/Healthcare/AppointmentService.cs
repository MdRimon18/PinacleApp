using DocTimes.Data;
using Domain.Entity.Settings;
using Microsoft.EntityFrameworkCore;

namespace DocTimes.Services.Healthcare
{
    public class AppointmentService
    {
        private readonly ApplicationDbContext _context;

        public AppointmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Appointment>> GetAllAppointments()
        {
            return await _context.Appointments
                .Where(a => a.Status != "Deleted")
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<Appointment?> GetAppointmentById(long appointmentId)
        {
            return await _context.Appointments
                .FirstOrDefaultAsync(a => a.AppointmentId == appointmentId && a.Status != "Deleted");
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByDoctor(long doctorId, DateTime? fromDate = null, DateTime? toDate = null)
        {
            var query = _context.Appointments
                .Where(a => a.DoctorId == doctorId && a.Status != "Deleted");

            if (fromDate.HasValue)
            {
                query = query.Where(a => a.AppointmentDate >= fromDate.Value);
            }

            if (toDate.HasValue)
            {
                query = query.Where(a => a.AppointmentDate <= toDate.Value);
            }

            return await query.OrderBy(a => a.AppointmentDate).ThenBy(a => a.StartTime).ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByPatient(long patientId)
        {
            return await _context.Appointments
                .Where(a => a.PatientId == patientId && a.Status != "Deleted")
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Appointment>> GetAppointmentsByEmail(string email)
        {
            return await _context.Appointments
                .Where(a => a.PatientEmail == email && a.Status != "Deleted")
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task<bool> CheckAvailability(long doctorId, DateTime appointmentDate, string startTime, string endTime)
        {
            var existingAppointment = await _context.Appointments
                .AnyAsync(a => a.DoctorId == doctorId
                    && a.AppointmentDate.Date == appointmentDate.Date
                    && a.AppointmentStatus != "Cancelled"
                    && a.Status != "Deleted"
                    && ((a.StartTime == startTime) ||
                        (string.Compare(a.StartTime, startTime) < 0 && string.Compare(a.EndTime, startTime) > 0) ||
                        (string.Compare(a.StartTime, endTime) < 0 && string.Compare(a.EndTime, endTime) > 0)));

            return !existingAppointment;
        }

        public async Task<long> CreateAppointment(Appointment appointment)
        {
            try
            {
                // Check if the slot is available
                var isAvailable = await CheckAvailability(
                    appointment.DoctorId,
                    appointment.AppointmentDate,
                    appointment.StartTime,
                    appointment.EndTime
                );

                if (!isAvailable)
                {
                    throw new Exception("The selected time slot is not available.");
                }

                appointment.AppointmentKey = Guid.NewGuid();
                appointment.EntryDateTime = DateTime.Now;
                appointment.AppointmentStatus = appointment.AppointmentStatus ?? "Pending";
                appointment.Status = appointment.Status ?? "Active";

                _context.Appointments.Add(appointment);
                await _context.SaveChangesAsync();

                return appointment.AppointmentId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while creating appointment: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateAppointmentStatus(long appointmentId, string status)
        {
            try
            {
                var appointment = await GetAppointmentById(appointmentId);
                if (appointment == null)
                    return false;

                appointment.AppointmentStatus = status;
                appointment.LastModifyDate = DateTime.Now;

                if (status == "Confirmed")
                {
                    appointment.ConfirmedDate = DateTime.Now;
                }
                else if (status == "Completed")
                {
                    appointment.CompletedDate = DateTime.Now;
                }
                else if (status == "Cancelled")
                {
                    appointment.CancelledDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while updating appointment status: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> CancelAppointment(long appointmentId, string? reason = null)
        {
            try
            {
                var appointment = await GetAppointmentById(appointmentId);
                if (appointment == null)
                    return false;

                appointment.AppointmentStatus = "Cancelled";
                appointment.CancelledDate = DateTime.Now;
                appointment.CancellationReason = reason;
                appointment.LastModifyDate = DateTime.Now;

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while cancelling appointment: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> Delete(long appointmentId)
        {
            try
            {
                var appointment = await GetAppointmentById(appointmentId);
                if (appointment == null)
                    return false;

                appointment.DeletedDate = DateTime.Now;
                appointment.Status = "Deleted";

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting appointment: {ex.Message}");
                return false;
            }
        }

        public async Task<IEnumerable<string>> GetAvailableTimeSlots(long doctorId, DateTime appointmentDate)
        {
            // Get doctor availability for the day
            var dayOfWeek = appointmentDate.DayOfWeek.ToString();
            var availability = await _context.DoctorAvailabilities
                .FirstOrDefaultAsync(a => a.DoctorId == doctorId
                    && a.DayOfWeek == dayOfWeek
                    && a.IsAvailable
                    && a.Status != "Deleted");

            if (availability == null)
                return new List<string>();

            // Get existing appointments for the day
            var existingAppointments = await _context.Appointments
                .Where(a => a.DoctorId == doctorId
                    && a.AppointmentDate.Date == appointmentDate.Date
                    && a.AppointmentStatus != "Cancelled"
                    && a.Status != "Deleted")
                .Select(a => new { a.StartTime, a.EndTime })
                .ToListAsync();

            // Generate time slots
            var slots = new List<string>();
            var startTime = TimeSpan.Parse(availability.StartTime);
            var endTime = TimeSpan.Parse(availability.EndTime);
            var slotDuration = TimeSpan.FromMinutes(availability.SlotDurationMinutes);

            var currentSlot = startTime;
            while (currentSlot.Add(slotDuration) <= endTime)
            {
                var slotStart = currentSlot.ToString(@"hh\:mm");
                var slotEnd = currentSlot.Add(slotDuration).ToString(@"hh\:mm");

                // Check if slot is already booked
                var isBooked = existingAppointments.Any(a =>
                    a.StartTime == slotStart ||
                    (string.Compare(a.StartTime, slotStart) < 0 && string.Compare(a.EndTime, slotStart) > 0));

                if (!isBooked)
                {
                    slots.Add(slotStart);
                }

                currentSlot = currentSlot.Add(slotDuration);
            }

            return slots;
        }
    }
}
