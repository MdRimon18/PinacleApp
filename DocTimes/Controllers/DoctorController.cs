using Microsoft.AspNetCore.Mvc;
using DocTimes.Services.Healthcare;
using Domain.Entity.Settings;

namespace DocTimes.Controllers
{
    public class DoctorController : Controller
    {
        private readonly DoctorService _doctorService;
        private readonly AppointmentService _appointmentService;
        private readonly DoctorAvailabilityService _availabilityService;

        public DoctorController(
            DoctorService doctorService,
            AppointmentService appointmentService,
            DoctorAvailabilityService availabilityService)
        {
            _doctorService = doctorService;
            _appointmentService = appointmentService;
            _availabilityService = availabilityService;
        }

        public async Task<IActionResult> List(bool isPartial = false)
        {
            var doctors = await _doctorService.GetAllDoctors();

            if (isPartial)
            {
                return PartialView("List", doctors);
            }

            return View(doctors);
        }

        public IActionResult Notification(bool isPartial = false)
        {
            if (isPartial)
            {
                return PartialView("Notification");
            }

            return View();
        }

        public IActionResult CreateProfile(bool isPartial = false)
        {
            if (isPartial)
            {
                return PartialView("CreateProfile");
            }

            return View();
        }

        public async Task<IActionResult> Calendar(long? doctorId, bool isPartial = false)
        {
            IEnumerable<Appointment> appointments = new List<Appointment>();

            if (doctorId.HasValue)
            {
                appointments = await _appointmentService.GetAppointmentsByDoctor(doctorId.Value);
            }

            ViewBag.Appointments = appointments;

            if (isPartial)
            {
                return PartialView("Calendar");
            }

            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetDoctorDetails(long doctorId)
        {
            try
            {
                var doctor = await _doctorService.GetDoctorById(doctorId);
                if (doctor == null)
                {
                    return NotFound(new { success = false, message = "Doctor not found." });
                }

                var services = await _doctorService.GetDoctorServices(doctorId);
                var availability = await _doctorService.GetDoctorAvailability(doctorId);

                return Ok(new
                {
                    success = true,
                    doctor = doctor,
                    services = services,
                    availability = availability
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> SearchDoctors(string? name, string? specialization, decimal? minFee, decimal? maxFee)
        {
            try
            {
                var doctors = await _doctorService.SearchDoctors(name, specialization, minFee, maxFee);

                return Ok(new { success = true, doctors = doctors });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> SaveDoctor([FromBody] Doctor doctor)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { success = false, message = "Invalid data provided." });
                }

                var doctorId = await _doctorService.SaveOrUpdate(doctor);

                if (doctorId > 0)
                {
                    return Ok(new
                    {
                        success = true,
                        message = "Doctor profile saved successfully!",
                        doctorId = doctorId
                    });
                }

                return BadRequest(new { success = false, message = "Failed to save doctor profile." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAppointments(long doctorId, string? fromDate, string? toDate)
        {
            try
            {
                DateTime? from = string.IsNullOrEmpty(fromDate) ? null : DateTime.Parse(fromDate);
                DateTime? to = string.IsNullOrEmpty(toDate) ? null : DateTime.Parse(toDate);

                var appointments = await _appointmentService.GetAppointmentsByDoctor(doctorId, from, to);

                return Ok(new { success = true, appointments = appointments });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAppointmentStatus(long appointmentId, string status)
        {
            try
            {
                var result = await _appointmentService.UpdateAppointmentStatus(appointmentId, status);

                if (result)
                {
                    return Ok(new { success = true, message = "Appointment status updated successfully." });
                }

                return BadRequest(new { success = false, message = "Failed to update appointment status." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
    }
}
