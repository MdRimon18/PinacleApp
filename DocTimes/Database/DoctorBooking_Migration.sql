-- Doctor Booking System - Database Migration Script
-- Run this script to create the required tables for the doctor booking functionality

USE [practiceDb]
GO

-- =============================================
-- Create Doctors Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Doctors]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Doctors](
        [DoctorId] [bigint] IDENTITY(1,1) NOT NULL,
        [DoctorKey] [uniqueidentifier] NOT NULL DEFAULT NEWID(),
        [DoctorName] [nvarchar](100) NOT NULL,
        [Email] [nvarchar](256) NOT NULL,
        [MobileNo] [nvarchar](20) NOT NULL,
        [SpecializationId] [bigint] NULL,
        [Specialization] [nvarchar](500) NULL,
        [Qualifications] [nvarchar](1000) NULL,
        [Biography] [nvarchar](2000) NULL,
        [ExperienceYears] [int] NULL,
        [ClinicName] [nvarchar](200) NULL,
        [ClinicAddress] [nvarchar](500) NULL,
        [ConsultationFee] [decimal](18, 2) NULL,
        [Rating] [decimal](3, 2) NULL,
        [TotalReviews] [int] NULL,
        [DoctorImgLink] [nvarchar](500) NULL,
        [AvailableDays] [nvarchar](max) NULL,
        [StartTime] [nvarchar](50) NULL,
        [EndTime] [nvarchar](50) NULL,
        [SlotDurationMinutes] [int] NULL,
        [IsAvailable] [bit] NOT NULL DEFAULT 1,
        [UserId] [bigint] NULL,
        [EntryDateTime] [datetime2](7) NULL,
        [EntryBy] [bigint] NULL,
        [LastModifyDate] [datetime2](7) NULL,
        [LastModifyBy] [bigint] NULL,
        [DeletedDate] [datetime2](7) NULL,
        [DeletedBy] [bigint] NULL,
        [Status] [nvarchar](max) NULL,
        CONSTRAINT [PK_Doctors] PRIMARY KEY CLUSTERED ([DoctorId] ASC)
    )

    CREATE UNIQUE INDEX [IX_Doctors_Email] ON [dbo].[Doctors] ([Email])
END
GO

-- =============================================
-- Create Patients Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Patients]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Patients](
        [PatientId] [bigint] IDENTITY(1,1) NOT NULL,
        [PatientKey] [uniqueidentifier] NOT NULL DEFAULT NEWID(),
        [PatientName] [nvarchar](100) NOT NULL,
        [Email] [nvarchar](256) NOT NULL,
        [MobileNo] [nvarchar](20) NOT NULL,
        [DateOfBirth] [datetime2](7) NULL,
        [Gender] [nvarchar](10) NULL,
        [BloodGroup] [nvarchar](15) NULL,
        [Address] [nvarchar](500) NULL,
        [City] [nvarchar](100) NULL,
        [State] [nvarchar](100) NULL,
        [CountryId] [bigint] NULL,
        [PostalCode] [nvarchar](20) NULL,
        [EmergencyContactName] [nvarchar](100) NULL,
        [EmergencyContactPhone] [nvarchar](20) NULL,
        [MedicalHistory] [nvarchar](1000) NULL,
        [Allergies] [nvarchar](500) NULL,
        [CurrentMedications] [nvarchar](500) NULL,
        [PatientImgLink] [nvarchar](500) NULL,
        [UserId] [bigint] NULL,
        [EntryDateTime] [datetime2](7) NULL,
        [EntryBy] [bigint] NULL,
        [LastModifyDate] [datetime2](7) NULL,
        [LastModifyBy] [bigint] NULL,
        [DeletedDate] [datetime2](7) NULL,
        [DeletedBy] [bigint] NULL,
        [Status] [nvarchar](max) NULL,
        CONSTRAINT [PK_Patients] PRIMARY KEY CLUSTERED ([PatientId] ASC)
    )

    CREATE UNIQUE INDEX [IX_Patients_Email] ON [dbo].[Patients] ([Email])
END
GO

-- =============================================
-- Create Appointments Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Appointments]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Appointments](
        [AppointmentId] [bigint] IDENTITY(1,1) NOT NULL,
        [AppointmentKey] [uniqueidentifier] NOT NULL DEFAULT NEWID(),
        [DoctorId] [bigint] NOT NULL,
        [PatientId] [bigint] NULL,
        [PatientName] [nvarchar](100) NOT NULL,
        [PatientEmail] [nvarchar](256) NOT NULL,
        [PatientPhone] [nvarchar](20) NULL,
        [AppointmentDate] [datetime2](7) NOT NULL,
        [StartTime] [nvarchar](20) NOT NULL,
        [EndTime] [nvarchar](20) NOT NULL,
        [DurationMinutes] [int] NOT NULL,
        [ServiceId] [bigint] NULL,
        [ServiceType] [nvarchar](100) NULL,
        [Reason] [nvarchar](1000) NULL,
        [TimeZone] [nvarchar](50) NULL,
        [AppointmentStatus] [nvarchar](50) NOT NULL,
        [ConsultationFee] [decimal](18, 2) NULL,
        [IsPaid] [bit] NOT NULL DEFAULT 0,
        [ConfirmedDate] [datetime2](7) NULL,
        [CompletedDate] [datetime2](7) NULL,
        [CancelledDate] [datetime2](7) NULL,
        [CancellationReason] [nvarchar](500) NULL,
        [Notes] [nvarchar](2000) NULL,
        [PrescriptionId] [bigint] NULL,
        [EntryDateTime] [datetime2](7) NULL,
        [EntryBy] [bigint] NULL,
        [LastModifyDate] [datetime2](7) NULL,
        [LastModifyBy] [bigint] NULL,
        [DeletedDate] [datetime2](7) NULL,
        [DeletedBy] [bigint] NULL,
        [Status] [nvarchar](max) NULL,
        CONSTRAINT [PK_Appointments] PRIMARY KEY CLUSTERED ([AppointmentId] ASC)
    )

    CREATE INDEX [IX_Appointments_DoctorId_AppointmentDate_StartTime]
        ON [dbo].[Appointments] ([DoctorId], [AppointmentDate], [StartTime])
END
GO

-- =============================================
-- Create DoctorAvailabilities Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DoctorAvailabilities]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DoctorAvailabilities](
        [AvailabilityId] [bigint] IDENTITY(1,1) NOT NULL,
        [AvailabilityKey] [uniqueidentifier] NOT NULL DEFAULT NEWID(),
        [DoctorId] [bigint] NOT NULL,
        [DayOfWeek] [nvarchar](20) NOT NULL,
        [StartTime] [nvarchar](20) NOT NULL,
        [EndTime] [nvarchar](20) NOT NULL,
        [SlotDurationMinutes] [int] NOT NULL DEFAULT 30,
        [IsAvailable] [bit] NOT NULL DEFAULT 1,
        [EffectiveFrom] [datetime2](7) NULL,
        [EffectiveTo] [datetime2](7) NULL,
        [Notes] [nvarchar](500) NULL,
        [EntryDateTime] [datetime2](7) NULL,
        [EntryBy] [bigint] NULL,
        [LastModifyDate] [datetime2](7) NULL,
        [LastModifyBy] [bigint] NULL,
        [DeletedDate] [datetime2](7) NULL,
        [DeletedBy] [bigint] NULL,
        [Status] [nvarchar](max) NULL,
        CONSTRAINT [PK_DoctorAvailabilities] PRIMARY KEY CLUSTERED ([AvailabilityId] ASC)
    )

    CREATE INDEX [IX_DoctorAvailabilities_DoctorId_DayOfWeek]
        ON [dbo].[DoctorAvailabilities] ([DoctorId], [DayOfWeek])
END
GO

-- =============================================
-- Create DoctorServices Table
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DoctorServices]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DoctorServices](
        [ServiceId] [bigint] IDENTITY(1,1) NOT NULL,
        [ServiceKey] [uniqueidentifier] NOT NULL DEFAULT NEWID(),
        [DoctorId] [bigint] NULL,
        [ServiceName] [nvarchar](200) NOT NULL,
        [Description] [nvarchar](1000) NULL,
        [DurationMinutes] [int] NOT NULL,
        [Price] [decimal](18, 2) NOT NULL,
        [IsActive] [bit] NOT NULL DEFAULT 1,
        [EntryDateTime] [datetime2](7) NULL,
        [EntryBy] [bigint] NULL,
        [LastModifyDate] [datetime2](7) NULL,
        [LastModifyBy] [bigint] NULL,
        [DeletedDate] [datetime2](7) NULL,
        [DeletedBy] [bigint] NULL,
        [Status] [nvarchar](max) NULL,
        CONSTRAINT [PK_DoctorServices] PRIMARY KEY CLUSTERED ([ServiceId] ASC)
    )
END
GO

PRINT 'Doctor Booking tables created successfully!'
GO

-- =============================================
-- Insert Sample Data
-- =============================================

-- Insert Sample Doctors
IF NOT EXISTS (SELECT 1 FROM [dbo].[Doctors])
BEGIN
    INSERT INTO [dbo].[Doctors]
    ([DoctorName], [Email], [MobileNo], [Specialization], [Qualifications], [Biography], [ExperienceYears],
     [ClinicName], [ClinicAddress], [ConsultationFee], [Rating], [TotalReviews], [DoctorImgLink],
     [IsAvailable], [EntryDateTime], [Status])
    VALUES
    ('Dr. John Smith', 'john.smith@clinic.com', '+1-555-0101', 'Cardiologist',
     'MD, FACC, Harvard Medical School',
     'Specializes in heart diseases with over 15 years of clinical experience. Board certified in Cardiology.',
     15, 'Heart Care Clinic', '123 Medical Plaza, New York, NY 10001', 150.00, 4.5, 85,
     '~/assets/doctor/doctor3.jpg', 1, GETDATE(), 'Active'),

    ('Dr. Emily Davis', 'emily.davis@clinic.com', '+1-555-0102', 'Pediatrician',
     'MBBS, MS, Stanford University',
     'Child specialist with expertise in developmental disorders and pediatric care.',
     10, 'Kids Health Center', '456 Children Ave, Los Angeles, CA 90001', 120.00, 4.7, 92,
     '~/assets/doctor/doctor1.jpg', 1, GETDATE(), 'Active'),

    ('Dr. Michael Chen', 'michael.chen@clinic.com', '+1-555-0103', 'Dermatologist',
     'MD, Dermatology, Johns Hopkins',
     'Expert in skin conditions, cosmetic dermatology, and laser treatments.',
     12, 'Skin Care Institute', '789 Beauty Boulevard, Miami, FL 33101', 130.00, 4.6, 78,
     '~/assets/doctor/doctor3.jpg', 1, GETDATE(), 'Active')

    PRINT 'Sample doctors inserted successfully!'
END
GO

-- Insert Sample Availability
IF NOT EXISTS (SELECT 1 FROM [dbo].[DoctorAvailabilities])
BEGIN
    DECLARE @DoctorId1 bigint, @DoctorId2 bigint, @DoctorId3 bigint

    SELECT @DoctorId1 = DoctorId FROM Doctors WHERE Email = 'john.smith@clinic.com'
    SELECT @DoctorId2 = DoctorId FROM Doctors WHERE Email = 'emily.davis@clinic.com'
    SELECT @DoctorId3 = DoctorId FROM Doctors WHERE Email = 'michael.chen@clinic.com'

    -- Dr. John Smith availability (Monday to Friday, 9 AM to 5 PM)
    INSERT INTO [dbo].[DoctorAvailabilities]
    ([DoctorId], [DayOfWeek], [StartTime], [EndTime], [SlotDurationMinutes], [IsAvailable], [EntryDateTime], [Status])
    VALUES
    (@DoctorId1, 'Monday', '09:00', '17:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId1, 'Tuesday', '09:00', '17:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId1, 'Wednesday', '09:00', '17:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId1, 'Thursday', '09:00', '17:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId1, 'Friday', '09:00', '17:00', 30, 1, GETDATE(), 'Active'),

    -- Dr. Emily Davis availability (Monday to Saturday, 10 AM to 6 PM)
    (@DoctorId2, 'Monday', '10:00', '18:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId2, 'Tuesday', '10:00', '18:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId2, 'Wednesday', '10:00', '18:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId2, 'Thursday', '10:00', '18:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId2, 'Friday', '10:00', '18:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId2, 'Saturday', '10:00', '14:00', 30, 1, GETDATE(), 'Active'),

    -- Dr. Michael Chen availability (Tuesday to Saturday, 11 AM to 7 PM)
    (@DoctorId3, 'Tuesday', '11:00', '19:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId3, 'Wednesday', '11:00', '19:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId3, 'Thursday', '11:00', '19:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId3, 'Friday', '11:00', '19:00', 30, 1, GETDATE(), 'Active'),
    (@DoctorId3, 'Saturday', '11:00', '15:00', 30, 1, GETDATE(), 'Active')

    PRINT 'Sample doctor availability inserted successfully!'
END
GO

-- Insert Sample Services
IF NOT EXISTS (SELECT 1 FROM [dbo].[DoctorServices])
BEGIN
    DECLARE @DoctorId1 bigint, @DoctorId2 bigint, @DoctorId3 bigint

    SELECT @DoctorId1 = DoctorId FROM Doctors WHERE Email = 'john.smith@clinic.com'
    SELECT @DoctorId2 = DoctorId FROM Doctors WHERE Email = 'emily.davis@clinic.com'
    SELECT @DoctorId3 = DoctorId FROM Doctors WHERE Email = 'michael.chen@clinic.com'

    INSERT INTO [dbo].[DoctorServices]
    ([DoctorId], [ServiceName], [Description], [DurationMinutes], [Price], [IsActive], [EntryDateTime], [Status])
    VALUES
    (@DoctorId1, 'General Consultation', 'Routine check-up and consultation', 30, 150.00, 1, GETDATE(), 'Active'),
    (@DoctorId1, 'ECG Test', 'Electrocardiogram test', 15, 75.00, 1, GETDATE(), 'Active'),
    (@DoctorId1, 'Follow-up Visit', 'Follow-up consultation', 15, 75.00, 1, GETDATE(), 'Active'),

    (@DoctorId2, 'Child Check-up', 'Routine pediatric examination', 30, 120.00, 1, GETDATE(), 'Active'),
    (@DoctorId2, 'Vaccination', 'Immunization services', 15, 50.00, 1, GETDATE(), 'Active'),
    (@DoctorId2, 'Growth Assessment', 'Child growth and development assessment', 30, 100.00, 1, GETDATE(), 'Active'),

    (@DoctorId3, 'Skin Consultation', 'General dermatology consultation', 30, 130.00, 1, GETDATE(), 'Active'),
    (@DoctorId3, 'Acne Treatment', 'Treatment for acne and skin conditions', 45, 200.00, 1, GETDATE(), 'Active'),
    (@DoctorId3, 'Cosmetic Consultation', 'Consultation for cosmetic procedures', 30, 150.00, 1, GETDATE(), 'Active')

    PRINT 'Sample services inserted successfully!'
END
GO

PRINT '============================================='
PRINT 'Database migration completed successfully!'
PRINT 'Sample data has been inserted.'
PRINT '============================================='
GO
