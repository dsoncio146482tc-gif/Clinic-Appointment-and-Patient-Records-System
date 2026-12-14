/* =====================================================================
   Clinic Appointment and Patient Records System
   02_seed.sql  -  lookup data and FICTIONAL demo data

   Run after 01_schema.sql on an EMPTY ClinicDB.
   Demo logins (demo only - change before real use):
       admin        / admin123      Administrator
       frontdesk1   / front123      Receptionist
       dr.sample1   / provider123   Provider
       dr.sample2   / provider123   Provider
   Dates are relative to today so the demo always looks current.
   ===================================================================== */
USE ClinicDB;
GO
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;   -- required for filtered indexes and indexed computed columns
SET ANSI_NULLS ON;
GO

/* ---------- Lookup tables (fixed ids; the application relies on them) ---------- */
INSERT INTO dbo.Roles (RoleId, RoleName) VALUES
    (1, N'Administrator'), (2, N'Receptionist'), (3, N'Provider');

INSERT INTO dbo.AppointmentStatuses (StatusId, StatusName) VALUES
    (1, N'Requested'), (2, N'Confirmed'), (3, N'Checked In'), (4, N'In Progress'),
    (5, N'Completed'), (6, N'Cancelled'), (7, N'No Show');

SET IDENTITY_INSERT dbo.AppointmentTypes ON;
INSERT INTO dbo.AppointmentTypes (TypeId, TypeName, DurationMinutes, DefaultFee) VALUES
    (1, N'Consultation', 30,  800.00),
    (2, N'Follow-up',    30,  500.00),
    (3, N'Check-up',     60, 1200.00);
SET IDENTITY_INSERT dbo.AppointmentTypes OFF;

INSERT INTO dbo.ClinicSettings (SettingKey, SettingValue) VALUES
    (N'ClinicName',      N'CareFirst Clinic'),
    (N'ClinicContact',   N'(082) 000 0000'),
    (N'ClinicAddress',   N'Sample Street, Davao City'),
    (N'ClinicEmail',     N'clinic@example.com'),
    (N'ReceiptHeader',   N'CareFirst Clinic - Official Receipt'),
    (N'ReceiptFooter',   N'Thank you. Please keep this receipt for your records.');
GO

/* ---------- Users and providers ---------- */
SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (UserId, RoleId, Username, PasswordHash, FullName, IsActive, CreatedAt) VALUES
    (1, 1, N'admin',       N'PBKDF2-SHA256$100000$Ea0aj/2aeOqRWFrdisWCCg==$qkZoJQ7GsE00YCeuebeHbFqBZMMsv6jMw6P/T/DWh+4=',       N'Admin User',       1, DATEADD(DAY, -400, SYSDATETIME())),
    (2, 2, N'frontdesk1',  N'PBKDF2-SHA256$100000$ehsDzNNI/RQ/eLhNwO125A==$tVghNrSeXD54MlXh1NZjbagW1zZjExkWtBvXw+yH6PA=',  N'Front Desk User',  1, DATEADD(DAY, -300, SYSDATETIME())),
    (3, 3, N'dr.sample1',  N'PBKDF2-SHA256$100000$n7osD5Krsis/XUlXjYwN0Q==$T9hPIbGQdXqueP1lFuDICs2U9ZZswbynaqLuyvTKEfo=',  N'Dr. Sample One',   1, DATEADD(DAY, -250, SYSDATETIME())),
    (4, 3, N'dr.sample2',  N'PBKDF2-SHA256$100000$G3C0zydgYTzfMowZ5Ugb9w==$qSE/AGhNrgUwMiYTJX+LY2jRYwETdZVVzndhgmJdU4k=',  N'Dr. Sample Two',   1, DATEADD(DAY, -200, SYSDATETIME())),
    (5, 3, N'dr.sample3',  N'PBKDF2-SHA256$100000$qramcTQ/uoORAu4mcO5mGg==$kzaXANEutE89BeVNXDRIj/+1jVGcUgd1JGac0ErWVW8=',  N'Dr. Sample Three', 1, DATEADD(DAY, -150, SYSDATETIME())),
    (6, 2, N'formerstaff', N'PBKDF2-SHA256$100000$lOg3+fLl6QXCPtxo15dANg==$H8euVmIzRpQuY8DE6U4BSLkbeX4juP5nQIpvDzVUD8E=', N'Former Staff',     0, DATEADD(DAY, -380, SYSDATETIME()));
SET IDENTITY_INSERT dbo.Users OFF;

SET IDENTITY_INSERT dbo.Providers ON;
INSERT INTO dbo.Providers (ProviderId, UserId, Specialty, ContactNumber, IsActive) VALUES
    (1, 3, N'General Medicine', N'0917 100 0001', 1),
    (2, 4, N'Pediatrics',       N'0917 100 0002', 1),
    (3, 5, N'Dermatology',      N'0917 100 0003', 0);
SET IDENTITY_INSERT dbo.Providers OFF;

/* Working days: DayOfWeek 0 = Sunday. Providers 1 and 2: Monday-Friday 9-5, lunch 12-1, 30-minute slots. */
INSERT INTO dbo.ProviderAvailability (ProviderId, DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd, SlotMinutes) VALUES
    (1, 1, '09:00', '17:00', '12:00', '13:00', 30), (1, 2, '09:00', '17:00', '12:00', '13:00', 30),
    (1, 3, '09:00', '17:00', '12:00', '13:00', 30), (1, 4, '09:00', '17:00', '12:00', '13:00', 30),
    (1, 5, '09:00', '17:00', '12:00', '13:00', 30),
    (2, 1, '09:00', '15:00', '12:00', '13:00', 30), (2, 2, '09:00', '15:00', '12:00', '13:00', 30),
    (2, 3, '09:00', '15:00', '12:00', '13:00', 30), (2, 4, '09:00', '15:00', '12:00', '13:00', 30),
    (2, 5, '09:00', '15:00', '12:00', '13:00', 30), (2, 6, '09:00', '15:00', NULL, NULL, 30),
    (3, 2, '10:00', '16:00', NULL, NULL, 30),       (3, 4, '10:00', '16:00', NULL, NULL, 30);
GO

/* ---------- Everything below needs today's date in one batch ---------- */
DECLARE @t0  datetime2(0) = CAST(CAST(SYSDATETIME() AS date) AS datetime2(0));   -- today 00:00
DECLARE @tm1 datetime2(0) = DATEADD(DAY, -1, @t0);
DECLARE @tm2 datetime2(0) = DATEADD(DAY, -2, @t0);
DECLARE @tm3 datetime2(0) = DATEADD(DAY, -3, @t0);
DECLARE @tp1 datetime2(0) = DATEADD(DAY,  1, @t0);
DECLARE @tp7 datetime2(0) = DATEADD(DAY,  7, @t0);

/* Blocked time: provider 1 is on leave next week */
INSERT INTO dbo.ProviderBlockedTime (ProviderId, StartTime, EndTime, Reason) VALUES
    (1, DATEADD(HOUR, 9, @tp7), DATEADD(HOUR, 17, @tp7), N'Leave');

/* Patients (P-0007 is inactive, P-0008 has not given consent yet) */
SET IDENTITY_INSERT dbo.Patients ON;
INSERT INTO dbo.Patients (PatientId, FullName, DateOfBirth, ContactNumber, EmergencyContactName, EmergencyContactNumber, ConsentGiven, ConsentDate, IsActive) VALUES
    (1, N'Maria Santos',    '1990-03-14', N'0917 000 0001', N'Rosa Santos',    N'0917 000 1001', 1, DATEADD(DAY, -365, CAST(@t0 AS date)), 1),
    (2, N'Juan Dela Cruz',  '1985-07-22', N'0917 000 0002', N'Ana Dela Cruz',  N'0917 000 1002', 1, DATEADD(DAY, -330, CAST(@t0 AS date)), 1),
    (3, N'Ana Reyes',       '2001-12-02', N'0917 000 0003', N'Luis Reyes',     N'0917 000 1003', 1, DATEADD(DAY, -300, CAST(@t0 AS date)), 1),
    (4, N'Carlo Mendoza',   '1978-05-30', N'0917 000 0004', N'Nina Mendoza',   N'0917 000 1004', 1, DATEADD(DAY, -280, CAST(@t0 AS date)), 1),
    (5, N'Liza Fernandez',  '1995-09-09', N'0917 000 0005', N'Ben Fernandez',  N'0917 000 1005', 1, DATEADD(DAY, -200, CAST(@t0 AS date)), 1),
    (6, N'Mark Villanueva', '2010-01-17', N'0917 000 0006', N'Joy Villanueva', N'0917 000 1006', 1, DATEADD(DAY, -150, CAST(@t0 AS date)), 1),
    (7, N'Grace Ramos',     '1969-04-25', N'0917 000 0007', N'Paul Ramos',     N'0917 000 1007', 1, DATEADD(DAY, -500, CAST(@t0 AS date)), 0),
    (8, N'Paolo Garcia',    '1999-08-11', N'0917 000 0008', N'Tess Garcia',    N'0917 000 1008', 0, NULL, 1);
SET IDENTITY_INSERT dbo.Patients OFF;

INSERT INTO dbo.PatientProfiles (PatientId, Allergies, MedicalHistory, Notes) VALUES
    (1, N'Sample: no known drug allergies', N'Sample medical history text.', N'Sample notes text.'),
    (2, N'Sample: penicillin',              N'Sample medical history text.', NULL),
    (3, NULL,                               N'Sample medical history text.', NULL),
    (4, N'Sample: pollen',                  NULL,                            NULL);

/* Appointments. Statuses: 1 Requested, 2 Confirmed, 3 Checked In, 4 In Progress, 5 Completed, 6 Cancelled, 7 No Show.
   Times are minutes after midnight: 540 = 09:00, 570 = 09:30, 600 = 10:00, 630 = 10:30, 660 = 11:00, 690 = 11:30,
   810 = 13:30, 840 = 14:00, 870 = 14:30, 900 = 15:00, 930 = 15:30. */
SET IDENTITY_INSERT dbo.Appointments ON;
INSERT INTO dbo.Appointments
    (AppointmentId, PatientId, ProviderId, TypeId, StatusId, StartTime, EndTime, ReasonForVisit, CancellationReason, CheckInTime, CreatedByUserId) VALUES
    ( 1, 1, 1, 1, 5, DATEADD(MINUTE, 540, @t0),  DATEADD(MINUTE, 570, @t0),  N'Sample reason', NULL, DATEADD(MINUTE, 532, @t0), 2),
    ( 2, 2, 1, 2, 4, DATEADD(MINUTE, 570, @t0),  DATEADD(MINUTE, 600, @t0),  N'Sample reason', NULL, DATEADD(MINUTE, 565, @t0), 2),
    ( 3, 3, 2, 3, 3, DATEADD(MINUTE, 600, @t0),  DATEADD(MINUTE, 660, @t0),  N'Sample reason', NULL, DATEADD(MINUTE, 612, @t0), 2),
    ( 4, 4, 1, 1, 3, DATEADD(MINUTE, 630, @t0),  DATEADD(MINUTE, 660, @t0),  NULL,             NULL, DATEADD(MINUTE, 620, @t0), 2),
    ( 5, 5, 2, 1, 2, DATEADD(MINUTE, 660, @t0),  DATEADD(MINUTE, 690, @t0),  NULL,             NULL, NULL, 2),
    ( 6, 6, 1, 2, 2, DATEADD(MINUTE, 810, @t0),  DATEADD(MINUTE, 840, @t0),  NULL,             NULL, NULL, 2),
    ( 7, 7, 2, 1, 6, DATEADD(MINUTE, 840, @tm1), DATEADD(MINUTE, 870, @tm1), NULL,             N'Patient asked for a later date', NULL, 2),
    ( 8, 8, 1, 3, 7, DATEADD(MINUTE, 900, @tm1), DATEADD(MINUTE, 960, @tm1), NULL,             NULL, NULL, 2),
    ( 9, 3, 1, 1, 5, DATEADD(MINUTE, 540, @tm1), DATEADD(MINUTE, 570, @tm1), N'Sample reason', NULL, DATEADD(MINUTE, 535, @tm1), 2),
    (10, 4, 1, 2, 5, DATEADD(MINUTE, 540, @tm2), DATEADD(MINUTE, 570, @tm2), N'Sample reason', NULL, DATEADD(MINUTE, 538, @tm2), 2),
    (11, 6, 2, 2, 1, DATEADD(MINUTE, 630, @tp1), DATEADD(MINUTE, 660, @tp1), N'Requested online', NULL, NULL, NULL),
    (12, 4, 1, 1, 2, DATEADD(MINUTE, 540, @tp1), DATEADD(MINUTE, 570, @tp1), NULL,             NULL, NULL, 2),
    (13, 2, 1, 1, 5, DATEADD(MINUTE, 540, @tm3), DATEADD(MINUTE, 570, @tm3), N'Sample reason', NULL, DATEADD(MINUTE, 536, @tm3), 2);
SET IDENTITY_INSERT dbo.Appointments OFF;

/* Visits: notes are written as drafts first, then marked complete (which locks them). */
SET IDENTITY_INSERT dbo.Visits ON;
INSERT INTO dbo.Visits (VisitId, AppointmentId, VisitDate, ChiefComplaint, Observations, TreatmentPlan, IsComplete, CompletedAt) VALUES
    (1,  1, CAST(@t0  AS date), N'Sample complaint text.', N'Sample observations text.', N'Sample treatment plan text.', 0, NULL),
    (2,  2, CAST(@t0  AS date), N'Sample complaint text.', NULL, NULL, 0, NULL),
    (3,  9, CAST(@tm1 AS date), N'Sample complaint text.', N'Sample observations text.', N'Sample treatment plan text.', 0, NULL),
    (4, 10, CAST(@tm2 AS date), N'Sample complaint text.', N'Sample observations text.', N'Sample treatment plan text.', 0, NULL),
    (5, 13, CAST(@tm3 AS date), N'Sample complaint text.', N'Sample observations text.', N'Sample treatment plan text.', 0, NULL);
SET IDENTITY_INSERT dbo.Visits OFF;

INSERT INTO dbo.Diagnoses (VisitId, Description) VALUES
    (1, N'Sample diagnosis A'), (1, N'Sample diagnosis B'),
    (3, N'Sample diagnosis C'), (4, N'Sample diagnosis D'), (5, N'Sample diagnosis E');

INSERT INTO dbo.Prescriptions (VisitId, MedicationName, Dosage, Frequency, Duration, Instructions) VALUES
    (1, N'Sample medicine', N'500 mg', N'3 times a day', N'5 days', N'Take after meals');

UPDATE dbo.Visits
SET IsComplete = 1,
    CompletedAt = SYSDATETIME()
WHERE VisitId IN (1, 3, 4, 5);          -- visit 2 stays a draft

/* Billing */
SET IDENTITY_INSERT dbo.Invoices ON;
INSERT INTO dbo.Invoices (InvoiceId, AppointmentId, InvoiceDate) VALUES
    (1,  1, CAST(@t0  AS date)),
    (2, 13, CAST(@tm3 AS date)),
    (3,  9, CAST(@tm1 AS date)),
    (4, 10, CAST(@tm2 AS date));
SET IDENTITY_INSERT dbo.Invoices OFF;

INSERT INTO dbo.InvoiceItems (InvoiceId, Description, Amount) VALUES
    (1, N'Consultation',        800.00), (1, N'Medical certificate',  700.00),
    (2, N'Consultation',        800.00), (2, N'Minor procedure',     1400.00),
    (3, N'Consultation',        800.00),
    (4, N'Follow-up',           500.00), (4, N'Laboratory',          1300.00);

INSERT INTO dbo.Payments (InvoiceId, Amount, PaymentDate, Method, ReceivedByUserId) VALUES
    (1, 1500.00, CAST(@t0  AS date), N'Cash', 2),     -- INV-0001 Paid
    (2, 1000.00, CAST(@tm3 AS date), N'Card', 2);     -- INV-0002 Partially Paid; INV-0003 and INV-0004 Unpaid

INSERT INTO dbo.AccessLogs (UserId, PatientId, Action, AccessTime) VALUES
    (2, 1, N'Viewed profile',   DATEADD(MINUTE, 545, @t0)),
    (3, 2, N'Opened visit note', DATEADD(MINUTE, 571, @t0)),
    (2, 3, N'Checked in',       DATEADD(MINUTE, 612, @t0)),
    (2, 8, N'Updated consent',  DATEADD(MINUTE, 940, @tm1));

PRINT 'Seed data loaded.';
GO
