# Doctor Booking System - Setup Guide

This document provides instructions for setting up and running the Doctor Booking functionality in the DocTimes application.

## Overview

The Doctor Booking System includes:
- Doctor profiles and management
- Patient registration
- Appointment scheduling with availability checking
- Doctor availability management
- Service/treatment management
- Multi-step booking flow with calendar interface

## Database Setup

### Step 1: Run the Migration Script

1. Open SQL Server Management Studio (SSMS)
2. Connect to your SQL Server instance: `RIMON618\DOTNETSERVER`
3. Open the migration script located at: `DocTimes/Database/DoctorBooking_Migration.sql`
4. Execute the script to:
   - Create all required tables (Doctors, Patients, Appointments, DoctorAvailabilities, DoctorServices)
   - Insert sample data (3 doctors with availability and services)

### Step 2: Verify Tables Created

Run this query to verify all tables exist:

```sql
SELECT TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_NAME IN ('Doctors', 'Patients', 'Appointments', 'DoctorAvailabilities', 'DoctorServices')
```

You should see all 5 tables listed.

### Step 3: Verify Sample Data

Check that sample doctors were inserted:

```sql
SELECT DoctorName, Specialization, Email, ConsultationFee, IsAvailable
FROM Doctors
WHERE Status = 'Active'
```

You should see 3 doctors:
- Dr. John Smith (Cardiologist) - $150
- Dr. Emily Davis (Pediatrician) - $120
- Dr. Michael Chen (Dermatologist) - $130

## Alternative: Entity Framework Migration

If you prefer to use Entity Framework migrations instead of the SQL script:

```bash
# In the DocTimes project directory
dotnet ef migrations add AddDoctorBookingEntities
dotnet ef database update
```

Note: The SQL script includes sample data, while EF migrations will only create empty tables.

## Project Structure

### Entities (Domain Layer)
Located in: `Domain/Entity/Settings/`
- `Doctor.cs` - Doctor profile information
- `Patient.cs` - Patient information
- `Appointment.cs` - Appointment bookings
- `DoctorAvailability.cs` - Doctor weekly schedules
- `DoctorService.cs` - Services/treatments offered

### Services (Business Logic)
Located in: `DocTimes/Services/Healthcare/`
- `DoctorService.cs` - Doctor CRUD and search
- `PatientService.cs` - Patient management
- `AppointmentService.cs` - Appointment booking and scheduling
- `DoctorAvailabilityService.cs` - Availability management

### Controllers
Located in: `DocTimes/Controllers/`
- `DoctorController.cs` - Doctor listing, search, profile management
- `BookingController.cs` - Appointment booking flow
- `DoctorAvailabilitySetupController.cs` - Weekly schedule setup
- `DoctorProfileController.cs` - Doctor profile creation
- `PatientController.cs` - Patient management

### Views
Located in: `DocTimes/Views/`
- `Doctor/List.cshtml` - Browse all available doctors
- `Booking/Calendar.cshtml` - Multi-step booking interface
- `Doctor/Calendar.cshtml` - Doctor's appointment calendar
- `Doctor/CreateProfile.cshtml` - Doctor profile creation

## Features Implemented

### 1. Doctor Management
- Create, read, update, delete doctor profiles
- Search doctors by name, specialization, consultation fee
- Display doctor ratings and reviews
- Manage doctor availability schedules
- Define services/treatments offered

### 2. Appointment Booking
- Browse available doctors
- Select appointment date and time
- Automatic availability checking (prevents double-booking)
- Multi-step booking wizard:
  1. Select date and time
  2. Choose service/treatment
  3. Enter patient details
  4. Confirm appointment
- Email confirmation (ready for integration)

### 3. Doctor Availability
- Set weekly schedules (day of week, start/end times)
- Define time slot durations (15, 30, 60 minutes)
- Manage multiple time blocks per day
- Availability validation during booking

### 4. Patient Management
- Patient registration
- Medical history tracking
- Appointment history
- Profile management

## API Endpoints

### Doctor Endpoints
```
GET  /Doctor/List - View all doctors
GET  /Doctor/GetDoctorDetails?doctorId={id} - Get doctor details
GET  /Doctor/SearchDoctors?name={name}&specialization={spec} - Search doctors
POST /Doctor/SaveDoctor - Create/update doctor profile
GET  /Doctor/GetAppointments?doctorId={id}&fromDate={date}&toDate={date} - Get appointments
POST /Doctor/UpdateAppointmentStatus - Update appointment status
```

### Booking Endpoints
```
GET  /Booking/Calendar?doctorId={id} - Booking page
POST /Booking/CreateAppointment - Book appointment
GET  /Booking/GetAvailableTimeSlots?doctorId={id}&date={date} - Get available slots
GET  /Booking/GetMyAppointments?email={email} - Get patient appointments
POST /Booking/CancelAppointment - Cancel appointment
```

## Testing the System

### 1. View Doctors List
Navigate to: `/Doctor/List`

You should see the 3 sample doctors with their:
- Name and specialization
- Qualifications
- Experience years
- Consultation fees
- Ratings
- "Book Appointment" buttons

### 2. Book an Appointment

1. Click "Book Appointment" on any doctor card
2. Select a date from the calendar
3. Choose appointment duration (15 min, 30 min, 1 hour)
4. Select an available time slot
5. Choose a service/treatment
6. Enter patient details (name, email)
7. Click "Schedule" to confirm

### 3. Verify Appointment Created

Check the database:

```sql
SELECT a.*, d.DoctorName
FROM Appointments a
INNER JOIN Doctors d ON a.DoctorId = d.DoctorId
WHERE a.Status = 'Active'
ORDER BY a.AppointmentDate DESC
```

### 4. Check Available Time Slots

Navigate to: `/Booking/GetAvailableTimeSlots?doctorId=1&date=2024-11-15`

This should return a JSON array of available time slots for that date.

## Customization

### Adding More Doctors

You can add more doctors:
1. Via SQL:
```sql
INSERT INTO Doctors (DoctorName, Email, MobileNo, Specialization, ConsultationFee, IsAvailable, EntryDateTime, Status)
VALUES ('Dr. Your Name', 'email@example.com', '+1-555-0000', 'Your Specialty', 100.00, 1, GETDATE(), 'Active')
```

2. Via the UI:
   - Navigate to `/Doctor/CreateProfile`
   - Fill in the doctor details
   - Submit the form

### Setting Doctor Availability

After adding a doctor, set their availability:

```sql
DECLARE @DoctorId bigint = 1 -- Replace with actual doctor ID

INSERT INTO DoctorAvailabilities (DoctorId, DayOfWeek, StartTime, EndTime, SlotDurationMinutes, IsAvailable, EntryDateTime, Status)
VALUES
(@DoctorId, 'Monday', '09:00', '17:00', 30, 1, GETDATE(), 'Active'),
(@DoctorId, 'Tuesday', '09:00', '17:00', 30, 1, GETDATE(), 'Active'),
-- Add more days as needed
```

### Configuring Appointment Durations

Default durations are:
- 15 minutes
- 30 minutes
- 60 minutes

You can modify these in the `Booking/Calendar.cshtml` view or add more options.

## Integration Points

### Email Notifications
To enable email confirmations:
1. Configure SMTP settings in `appsettings.json`
2. Update `BookingController.CreateAppointment` to send confirmation emails
3. Use the existing `EmailService` helper class

### Payment Integration
To add payment processing:
1. Integrate payment gateway (Stripe, PayPal, etc.)
2. Update `Appointment.IsPaid` field after successful payment
3. Add payment validation before appointment confirmation

### Calendar Synchronization
To sync with external calendars:
1. Generate ICS files for appointments
2. Implement Google Calendar/Outlook integration
3. Add webhook for real-time updates

## Troubleshooting

### Tables Not Created
- Verify connection string in `appsettings.json`
- Check SQL Server is running
- Ensure you have permission to create tables

### No Doctors Showing
- Run the sample data insertion part of the migration script
- Check `Doctors` table: `SELECT * FROM Doctors WHERE Status = 'Active'`
- Verify `IsAvailable = 1`

### Appointment Booking Fails
- Check browser console for JavaScript errors
- Verify API endpoint is returning 200 status
- Check that doctor has availability set for the selected day
- Ensure the time slot is not already booked

### Time Slots Not Available
- Verify doctor has `DoctorAvailability` records for that day of week
- Check that selected date is not in the past
- Ensure no existing appointments conflict with the time slot

## Next Steps

1. **Run the migration script** to create tables and insert sample data
2. **Build and run the application**
3. **Navigate to `/Doctor/List`** to see the doctors
4. **Click "Book Appointment"** to test the booking flow
5. **Verify appointments** are saved in the database

## Support

For issues or questions:
1. Check the database migration script execution logs
2. Review browser console for JavaScript errors
3. Check application logs for backend errors
4. Verify all services are registered in `Program.cs`

## Technologies Used

- **Backend**: ASP.NET Core MVC 8.0
- **ORM**: Entity Framework Core
- **Database**: SQL Server
- **Frontend**: Razor Views, jQuery, Bootstrap 5
- **Calendar UI**: jQuery UI Datepicker, FullCalendar

## License

This project is part of the DocTimes application.
