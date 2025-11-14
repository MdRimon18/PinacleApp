using DocTimes.Data;
using Domain.Entity.Settings;
using Microsoft.EntityFrameworkCore;

namespace DocTimes.Services.Healthcare
{
    public class PatientService
    {
        private readonly ApplicationDbContext _context;

        public PatientService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Patient>> GetAllPatients()
        {
            return await _context.Patients
                .Where(p => p.Status != "Deleted")
                .OrderBy(p => p.PatientName)
                .ToListAsync();
        }

        public async Task<Patient?> GetPatientById(long patientId)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.PatientId == patientId && p.Status != "Deleted");
        }

        public async Task<Patient?> GetPatientByEmail(string email)
        {
            return await _context.Patients
                .FirstOrDefaultAsync(p => p.Email == email && p.Status != "Deleted");
        }

        public async Task<IEnumerable<Patient>> SearchPatients(string? name = null, string? email = null, string? phone = null)
        {
            var query = _context.Patients.Where(p => p.Status != "Deleted");

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(p => p.PatientName.Contains(name));
            }

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(p => p.Email.Contains(email));
            }

            if (!string.IsNullOrEmpty(phone))
            {
                query = query.Where(p => p.MobileNo.Contains(phone));
            }

            return await query.OrderBy(p => p.PatientName).ToListAsync();
        }

        public async Task<long> SaveOrUpdate(Patient patient)
        {
            try
            {
                if (patient.PatientId == 0)
                {
                    // New patient
                    patient.PatientKey = Guid.NewGuid();
                    patient.EntryDateTime = DateTime.Now;
                    patient.Status = patient.Status ?? "Active";

                    _context.Patients.Add(patient);
                }
                else
                {
                    // Update existing patient
                    var existingPatient = await _context.Patients.FindAsync(patient.PatientId);
                    if (existingPatient == null)
                        return 0;

                    patient.LastModifyDate = DateTime.Now;

                    _context.Entry(existingPatient).CurrentValues.SetValues(patient);
                }

                await _context.SaveChangesAsync();
                return patient.PatientId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while saving patient: {ex.Message}");
                return 0;
            }
        }

        public async Task<bool> Delete(long patientId)
        {
            try
            {
                var patient = await GetPatientById(patientId);
                if (patient == null)
                    return false;

                patient.DeletedDate = DateTime.Now;
                patient.Status = "Deleted";

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while deleting patient: {ex.Message}");
                return false;
            }
        }
    }
}
