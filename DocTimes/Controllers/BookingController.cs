using Microsoft.AspNetCore.Mvc;
using DocTimes.Services.Healthcare;
using Domain.Entity.Settings;

namespace DocTimes.Controllers
{
    public class BookingController : Controller
    {
        private readonly DoctorService _doctorService;
        private readonly AppointmentService _appointmentService;
        private readonly PatientService _patientService;

        public BookingController(
            DoctorService doctorService,
            AppointmentService appointmentService,
            PatientService patientService)
        {
            _doctorService = doctorService;
            _appointmentService = appointmentService;
            _patientService = patientService;
        }

        public async Task<IActionResult> Calendar(long? doctorId, bool isPartial = false)
        {
            Doctor? doctor = null;
            if (doctorId.HasValue)
            {
                doctor = await _doctorService.GetDoctorById(doctorId.Value);
            }

            ViewBag.Doctor = doctor;

            if (isPartial)
            {
                return PartialView("Calendar");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAppointment([FromBody] Appointment appointment)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Invalid data provided." });
                }

                // Check if patient exists by email
                var existingPatient = await _patientService.GetPatientByEmail(appointment.PatientEmail);
                if (existingPatient != null)
                {
                    appointment.PatientId = existingPatient.PatientId;
                }

                var appointmentId = await _appointmentService.CreateAppointment(appointment);

                if (appointmentId > 0)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Appointment booked successfully!",
                        appointmentId = appointmentId
                    });
                }

                return BadRequest(new { success = false, message = "Failed to create appointment." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAvailableTimeSlots(long doctorId, string date)
        {
            try
            {
                if (!DateTime.TryParse(date, out DateTime appointmentDate))
                {
                    return BadRequest(new { success = false, message = "Invalid date format." });
                }

                var slots = await _appointmentService.GetAvailableTimeSlots(doctorId, appointmentDate);

                return Ok(new { success = true, slots = slots });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMyAppointments(string email)
        {
            try
            {
                var appointments = await _appointmentService.GetAppointmentsByEmail(email);

                return Ok(new { success = true, appointments = appointments });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CancelAppointment(long appointmentId, string? reason)
        {
            try
            {
                var result = await _appointmentService.CancelAppointment(appointmentId, reason);

                if (result)
                {
                    return Ok(new { success = true, message = "Appointment cancelled successfully." });
                }

                return BadRequest(new { success = false, message = "Failed to cancel appointment." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
