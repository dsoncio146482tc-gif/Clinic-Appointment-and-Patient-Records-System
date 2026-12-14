/* =====================================================================
   Clinic Appointment and Patient Records System
   01_schema.sql  -  tables, constraints, indexes, triggers and views

   Safe to re-run: it drops and re-creates every object (development use).
   DO NOT run it on a database that holds real data.

   Design rules (see Database/DataDictionary.md for the full explanation)
   - Third normal form: no derived value is stored twice. Patient, provider,
     invoice total and invoice status are derived through relationships/views.
   - No cascading deletes. Clinical and billing rows are kept; people and
     providers are marked inactive instead of being deleted.
   - Business rules that must never be broken are enforced here (CHECK,
     UNIQUE, FOREIGN KEY, triggers). The C# manager classes enforce the same
     rules first so users get friendly messages.
   ===================================================================== */
USE ClinicDB;
GO
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;   -- required for filtered indexes and indexed computed columns
SET ANSI_NULLS ON;
GO

/* ---------- 0. Clean up (re-runnable) ---------- */
DROP VIEW  IF EXISTS dbo.vw_InvoiceSummary;
DROP VIEW  IF EXISTS dbo.vw_AppointmentDetails;
DROP TABLE IF EXISTS dbo.Payments;
DROP TABLE IF EXISTS dbo.InvoiceItems;
DROP TABLE IF EXISTS dbo.Invoices;
DROP TABLE IF EXISTS dbo.Prescriptions;
DROP TABLE IF EXISTS dbo.Diagnoses;
DROP TABLE IF EXISTS dbo.Visits;
DROP TABLE IF EXISTS dbo.Appointments;
DROP TABLE IF EXISTS dbo.AppointmentStatuses;
DROP TABLE IF EXISTS dbo.AppointmentTypes;
DROP TABLE IF EXISTS dbo.ProviderBlockedTime;
DROP TABLE IF EXISTS dbo.ProviderAvailability;
DROP TABLE IF EXISTS dbo.AccessLogs;
DROP TABLE IF EXISTS dbo.PatientProfiles;
DROP TABLE IF EXISTS dbo.Patients;
DROP TABLE IF EXISTS dbo.Providers;
DROP TABLE IF EXISTS dbo.Users;
DROP TABLE IF EXISTS dbo.Roles;
DROP TABLE IF EXISTS dbo.ClinicSettings;
GO

/* =====================================================================
   1. Security: Roles, Users
   ===================================================================== */
CREATE TABLE dbo.Roles
(
    RoleId   int          NOT NULL CONSTRAINT PK_Roles PRIMARY KEY,   -- 1 Administrator, 2 Receptionist, 3 Provider
    RoleName nvarchar(30) NOT NULL CONSTRAINT UQ_Roles_RoleName UNIQUE
);
GO

CREATE TABLE dbo.Users
(
    UserId       int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    RoleId       int           NOT NULL CONSTRAINT FK_Users_Roles REFERENCES dbo.Roles (RoleId),
    Username     nvarchar(50)  NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    -- Format: PBKDF2-SHA256$<iterations>$<base64 salt>$<base64 hash>  (never plain text)
    PasswordHash nvarchar(256) NOT NULL,
    FullName     nvarchar(100) NOT NULL,
    IsActive     bit           NOT NULL CONSTRAINT DF_Users_IsActive  DEFAULT (1),
    CreatedAt    datetime2(0)  NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Users_Username CHECK (LEN(LTRIM(RTRIM(Username))) >= 3),
    CONSTRAINT CK_Users_FullName CHECK (LEN(LTRIM(RTRIM(FullName))) > 0)
);
GO
CREATE INDEX IX_Users_RoleId ON dbo.Users (RoleId);
GO

/* =====================================================================
   2. Settings (use case: Configure clinic settings)
   ===================================================================== */
CREATE TABLE dbo.ClinicSettings
(
    SettingKey   nvarchar(50)  NOT NULL CONSTRAINT PK_ClinicSettings PRIMARY KEY,
    SettingValue nvarchar(500) NOT NULL
);
GO

/* =====================================================================
   3. Providers and their schedule
   ===================================================================== */
CREATE TABLE dbo.Providers
(
    ProviderId    int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Providers PRIMARY KEY,
    UserId        int           NOT NULL,
    Specialty     nvarchar(100) NOT NULL,
    ContactNumber nvarchar(30)  NULL,
    IsActive      bit           NOT NULL CONSTRAINT DF_Providers_IsActive DEFAULT (1),
    CONSTRAINT UQ_Providers_UserId UNIQUE (UserId),                 -- one profile per user account
    CONSTRAINT FK_Providers_Users  FOREIGN KEY (UserId) REFERENCES dbo.Users (UserId)
);
GO

CREATE TABLE dbo.ProviderAvailability
(
    AvailabilityId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProviderAvailability PRIMARY KEY,
    ProviderId     int      NOT NULL CONSTRAINT FK_ProviderAvailability_Providers REFERENCES dbo.Providers (ProviderId),
    DayOfWeek      tinyint  NOT NULL,       -- 0 = Sunday ... 6 = Saturday (same as .NET DayOfWeek)
    StartTime      time(0)  NOT NULL,
    EndTime        time(0)  NOT NULL,
    BreakStart     time(0)  NULL,
    BreakEnd       time(0)  NULL,
    SlotMinutes    int      NOT NULL,
    CONSTRAINT UQ_ProviderAvailability_Day   UNIQUE (ProviderId, DayOfWeek),
    CONSTRAINT CK_ProviderAvailability_Day   CHECK (DayOfWeek BETWEEN 0 AND 6),
    CONSTRAINT CK_ProviderAvailability_Hours CHECK (EndTime > StartTime),
    CONSTRAINT CK_ProviderAvailability_Slot  CHECK (SlotMinutes BETWEEN 5 AND 240),
    CONSTRAINT CK_ProviderAvailability_Break CHECK
    (
        (BreakStart IS NULL AND BreakEnd IS NULL)
        OR (BreakStart IS NOT NULL AND BreakEnd IS NOT NULL
            AND BreakStart < BreakEnd AND BreakStart >= StartTime AND BreakEnd <= EndTime)
    )
);
GO

CREATE TABLE dbo.ProviderBlockedTime
(
    BlockId    int IDENTITY(1,1) NOT NULL CONSTRAINT PK_ProviderBlockedTime PRIMARY KEY,
    ProviderId int           NOT NULL CONSTRAINT FK_ProviderBlockedTime_Providers REFERENCES dbo.Providers (ProviderId),
    StartTime  datetime2(0)  NOT NULL,
    EndTime    datetime2(0)  NOT NULL,
    Reason     nvarchar(200) NULL,
    CONSTRAINT CK_ProviderBlockedTime_Range CHECK (EndTime > StartTime)
);
GO
CREATE INDEX IX_ProviderBlockedTime_Provider ON dbo.ProviderBlockedTime (ProviderId, StartTime);
GO

/* =====================================================================
   4. Patients
   ===================================================================== */
CREATE TABLE dbo.Patients
(
    PatientId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Patients PRIMARY KEY,
    -- Unique, human-readable number built from the identity value: P-0001, P-0002, ...
    PatientNumber AS ('P-' + RIGHT('0000' + CONVERT(varchar(10), PatientId),
                                   CASE WHEN PatientId < 10000 THEN 4 ELSE LEN(CONVERT(varchar(10), PatientId)) END)) PERSISTED NOT NULL,
    FullName               nvarchar(100) NOT NULL,
    DateOfBirth            date          NOT NULL,
    ContactNumber          nvarchar(30)  NOT NULL,
    EmergencyContactName   nvarchar(100) NOT NULL,
    EmergencyContactNumber nvarchar(30)  NOT NULL,
    ConsentGiven           bit           NOT NULL CONSTRAINT DF_Patients_ConsentGiven DEFAULT (0),
    ConsentDate            date          NULL,
    IsActive               bit           NOT NULL CONSTRAINT DF_Patients_IsActive DEFAULT (1),
    CONSTRAINT UQ_Patients_PatientNumber UNIQUE (PatientNumber),
    CONSTRAINT CK_Patients_FullName CHECK (LEN(LTRIM(RTRIM(FullName))) > 0),
    CONSTRAINT CK_Patients_DateOfBirth CHECK (DateOfBirth <= CAST(GETDATE() AS date)),
    -- consent and its date always go together
    CONSTRAINT CK_Patients_Consent CHECK
    (
        (ConsentGiven = 1 AND ConsentDate IS NOT NULL)
        OR (ConsentGiven = 0 AND ConsentDate IS NULL)
    )
);
GO
CREATE INDEX IX_Patients_FullName ON dbo.Patients (FullName);
GO

CREATE TABLE dbo.PatientProfiles
(
    ProfileId      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_PatientProfiles PRIMARY KEY,
    PatientId      int            NOT NULL,
    Allergies      nvarchar(500)  NULL,
    MedicalHistory nvarchar(1000) NULL,
    Notes          nvarchar(1000) NULL,
    CONSTRAINT UQ_PatientProfiles_PatientId UNIQUE (PatientId),     -- at most one profile per patient
    CONSTRAINT FK_PatientProfiles_Patients  FOREIGN KEY (PatientId) REFERENCES dbo.Patients (PatientId)
);
GO

/* Who looked at which patient record (optional audit trail). */
CREATE TABLE dbo.AccessLogs
(
    LogId      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AccessLogs PRIMARY KEY,
    UserId     int          NOT NULL CONSTRAINT FK_AccessLogs_Users    REFERENCES dbo.Users (UserId),
    PatientId  int          NOT NULL CONSTRAINT FK_AccessLogs_Patients REFERENCES dbo.Patients (PatientId),
    Action     nvarchar(50) NOT NULL,
    AccessTime datetime2(0) NOT NULL CONSTRAINT DF_AccessLogs_AccessTime DEFAULT (SYSDATETIME())
);
GO
CREATE INDEX IX_AccessLogs_Patient ON dbo.AccessLogs (PatientId, AccessTime);
GO

/* =====================================================================
   5. Appointments
   ===================================================================== */
CREATE TABLE dbo.AppointmentTypes
(
    TypeId          int IDENTITY(1,1) NOT NULL CONSTRAINT PK_AppointmentTypes PRIMARY KEY,
    TypeName        nvarchar(50)  NOT NULL CONSTRAINT UQ_AppointmentTypes_TypeName UNIQUE,
    DurationMinutes int           NOT NULL,
    DefaultFee      decimal(10,2) NOT NULL,
    CONSTRAINT CK_AppointmentTypes_Duration CHECK (DurationMinutes BETWEEN 5 AND 480),
    CONSTRAINT CK_AppointmentTypes_Fee      CHECK (DefaultFee >= 0)
);
GO

/* Fixed ids: statuses 1-5 HOLD the provider's time slot, 6-7 RELEASE it. */
CREATE TABLE dbo.AppointmentStatuses
(
    StatusId   int         NOT NULL CONSTRAINT PK_AppointmentStatuses PRIMARY KEY,  -- 1 Requested, 2 Confirmed, 3 Checked In, 4 In Progress, 5 Completed, 6 Cancelled, 7 No Show
    StatusName nvarchar(30) NOT NULL CONSTRAINT UQ_AppointmentStatuses_StatusName UNIQUE
);
GO

CREATE TABLE dbo.Appointments
(
    AppointmentId      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Appointments PRIMARY KEY,
    PatientId          int NOT NULL CONSTRAINT FK_Appointments_Patients  REFERENCES dbo.Patients (PatientId),
    ProviderId         int NOT NULL CONSTRAINT FK_Appointments_Providers REFERENCES dbo.Providers (ProviderId),
    TypeId             int NOT NULL CONSTRAINT FK_Appointments_Types     REFERENCES dbo.AppointmentTypes (TypeId),
    StatusId           int NOT NULL CONSTRAINT DF_Appointments_StatusId DEFAULT (1),
    -- EndTime is a snapshot (StartTime + the type's duration when booked) so old
    -- appointments keep their length even if the type's duration changes later.
    StartTime          datetime2(0)  NOT NULL,
    EndTime            datetime2(0)  NOT NULL,
    ReasonForVisit     nvarchar(300) NULL,
    CancellationReason nvarchar(300) NULL,
    CheckInTime        datetime2(0)  NULL,
    -- NULL when a patient requested the appointment without logging in
    CreatedByUserId    int NULL CONSTRAINT FK_Appointments_Users REFERENCES dbo.Users (UserId),
    CONSTRAINT FK_Appointments_Statuses FOREIGN KEY (StatusId) REFERENCES dbo.AppointmentStatuses (StatusId),
    CONSTRAINT CK_Appointments_Range  CHECK (EndTime > StartTime),
    CONSTRAINT CK_Appointments_CancelReason CHECK
        (StatusId <> 6 OR NULLIF(LTRIM(RTRIM(CancellationReason)), N'') IS NOT NULL),
    CONSTRAINT CK_Appointments_CheckIn CHECK
        (StatusId NOT IN (3, 4, 5) OR CheckInTime IS NOT NULL)
);
GO
CREATE INDEX IX_Appointments_Provider ON dbo.Appointments (ProviderId, StartTime) INCLUDE (EndTime, StatusId);
CREATE INDEX IX_Appointments_Patient  ON dbo.Appointments (PatientId, StartTime);
CREATE INDEX IX_Appointments_Status   ON dbo.Appointments (StatusId, StartTime);
-- First line of defence against double booking: one active appointment per provider and start time.
CREATE UNIQUE INDEX UX_Appointments_ProviderSlot ON dbo.Appointments (ProviderId, StartTime) WHERE StatusId <= 5;
GO

/* =====================================================================
   6. Visits (clinical notes)
   ===================================================================== */
CREATE TABLE dbo.Visits
(
    VisitId        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Visits PRIMARY KEY,
    -- Patient and provider are reached through the appointment (no duplicate columns).
    AppointmentId  int            NOT NULL,
    VisitDate      date           NOT NULL,       -- the day the visit really took place
    ChiefComplaint nvarchar(500)  NOT NULL,
    Observations   nvarchar(2000) NULL,
    TreatmentPlan  nvarchar(2000) NULL,
    IsComplete     bit            NOT NULL CONSTRAINT DF_Visits_IsComplete DEFAULT (0),
    CompletedAt    datetime2(0)   NULL,
    CONSTRAINT UQ_Visits_AppointmentId UNIQUE (AppointmentId),       -- one visit note per appointment
    CONSTRAINT FK_Visits_Appointments  FOREIGN KEY (AppointmentId) REFERENCES dbo.Appointments (AppointmentId),
    CONSTRAINT CK_Visits_Completion CHECK
        ((IsComplete = 1 AND CompletedAt IS NOT NULL) OR (IsComplete = 0 AND CompletedAt IS NULL))
);
GO

CREATE TABLE dbo.Diagnoses
(
    DiagnosisId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Diagnoses PRIMARY KEY,
    VisitId     int           NOT NULL CONSTRAINT FK_Diagnoses_Visits REFERENCES dbo.Visits (VisitId),
    Description nvarchar(300) NOT NULL,
    CONSTRAINT CK_Diagnoses_Description CHECK (LEN(LTRIM(RTRIM(Description))) > 0)
);
GO
CREATE INDEX IX_Diagnoses_Visit ON dbo.Diagnoses (VisitId);
GO

CREATE TABLE dbo.Prescriptions
(
    PrescriptionId int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Prescriptions PRIMARY KEY,
    VisitId        int           NOT NULL CONSTRAINT FK_Prescriptions_Visits REFERENCES dbo.Visits (VisitId),
    MedicationName nvarchar(100) NOT NULL,
    Dosage         nvarchar(50)  NULL,
    Frequency      nvarchar(50)  NULL,
    Duration       nvarchar(50)  NULL,
    Instructions   nvarchar(300) NULL,
    CONSTRAINT CK_Prescriptions_Medication CHECK (LEN(LTRIM(RTRIM(MedicationName))) > 0)
);
GO
CREATE INDEX IX_Prescriptions_Visit ON dbo.Prescriptions (VisitId);
GO

/* =====================================================================
   7. Billing
   The invoice total, amount paid, balance and status are NOT stored.
   They are calculated from InvoiceItems and Payments (view vw_InvoiceSummary).
   ===================================================================== */
CREATE TABLE dbo.Invoices
(
    InvoiceId     int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Invoices PRIMARY KEY,
    InvoiceNumber AS ('INV-' + RIGHT('0000' + CONVERT(varchar(10), InvoiceId),
                                     CASE WHEN InvoiceId < 10000 THEN 4 ELSE LEN(CONVERT(varchar(10), InvoiceId)) END)) PERSISTED NOT NULL,
    AppointmentId int  NOT NULL,
    InvoiceDate   date NOT NULL CONSTRAINT DF_Invoices_InvoiceDate DEFAULT (CAST(SYSDATETIME() AS date)),
    CONSTRAINT UQ_Invoices_InvoiceNumber  UNIQUE (InvoiceNumber),
    CONSTRAINT UQ_Invoices_AppointmentId  UNIQUE (AppointmentId),    -- one invoice per appointment
    CONSTRAINT FK_Invoices_Appointments   FOREIGN KEY (AppointmentId) REFERENCES dbo.Appointments (AppointmentId)
);
GO

CREATE TABLE dbo.InvoiceItems
(
    ItemId      int IDENTITY(1,1) NOT NULL CONSTRAINT PK_InvoiceItems PRIMARY KEY,
    InvoiceId   int           NOT NULL CONSTRAINT FK_InvoiceItems_Invoices REFERENCES dbo.Invoices (InvoiceId),
    Description nvarchar(200) NOT NULL,
    Amount      decimal(10,2) NOT NULL,
    CONSTRAINT CK_InvoiceItems_Description CHECK (LEN(LTRIM(RTRIM(Description))) > 0),
    CONSTRAINT CK_InvoiceItems_Amount      CHECK (Amount > 0)
);
GO
CREATE INDEX IX_InvoiceItems_Invoice ON dbo.InvoiceItems (InvoiceId);
GO

CREATE TABLE dbo.Payments
(
    PaymentId        int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Payments PRIMARY KEY,
    ReceiptNumber    AS ('RCT-' + RIGHT('0000' + CONVERT(varchar(10), PaymentId),
                                        CASE WHEN PaymentId < 10000 THEN 4 ELSE LEN(CONVERT(varchar(10), PaymentId)) END)) PERSISTED NOT NULL,
    InvoiceId        int           NOT NULL CONSTRAINT FK_Payments_Invoices REFERENCES dbo.Invoices (InvoiceId),
    Amount           decimal(10,2) NOT NULL,
    PaymentDate      date          NOT NULL CONSTRAINT DF_Payments_PaymentDate DEFAULT (CAST(SYSDATETIME() AS date)),
    Method           nvarchar(20)  NOT NULL,
    ReceivedByUserId int           NOT NULL CONSTRAINT FK_Payments_Users REFERENCES dbo.Users (UserId),
    CONSTRAINT CK_Payments_Amount CHECK (Amount > 0),
    CONSTRAINT CK_Payments_Method CHECK (Method IN (N'Cash', N'Card', N'E-wallet', N'Bank transfer'))
);
GO
CREATE INDEX IX_Payments_Invoice ON dbo.Payments (InvoiceId);
GO

/* =====================================================================
   8. Triggers: rules that a CHECK constraint cannot express
      Every trigger rolls back the change and raises an error that the
      C# data layer turns into a friendly message.
   ===================================================================== */

/* 8.1 A user linked to a provider profile must have the Provider role. */
CREATE TRIGGER dbo.trg_Providers_UserIsProvider
ON dbo.Providers
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM inserted AS i
               JOIN dbo.Users AS u ON u.UserId = i.UserId
               JOIN dbo.Roles AS r ON r.RoleId = u.RoleId
               WHERE r.RoleName <> N'Provider')
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51000, N'A provider profile can only be linked to a user with the Provider role.', 1;
    END;
END;
GO

/* 8.2 A provider cannot be double-booked or booked during blocked time.
       UPDLOCK + HOLDLOCK keep two receptionists from booking the same
       time at the same moment (the second one waits, then fails). */
CREATE TRIGGER dbo.trg_Appointments_NoConflict
ON dbo.Appointments
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF NOT (UPDATE(ProviderId) OR UPDATE(StartTime) OR UPDATE(EndTime) OR UPDATE(StatusId))
        RETURN;

    IF EXISTS (SELECT 1
               FROM inserted AS i
               JOIN dbo.Appointments AS a WITH (UPDLOCK, HOLDLOCK)
                 ON  a.ProviderId    = i.ProviderId
                 AND a.AppointmentId <> i.AppointmentId
                 AND a.StatusId      <= 5
                 AND a.StartTime     <  i.EndTime
                 AND a.EndTime       >  i.StartTime
               WHERE i.StatusId <= 5)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51001, N'The provider already has an appointment that overlaps this time.', 1;
    END;

    IF EXISTS (SELECT 1
               FROM inserted AS i
               JOIN dbo.ProviderBlockedTime AS b
                 ON  b.ProviderId = i.ProviderId
                 AND b.StartTime  < i.EndTime
                 AND b.EndTime    > i.StartTime
               WHERE i.StatusId <= 5)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51002, N'The provider has blocked time during this slot.', 1;
    END;
END;
GO

/* 8.3 New bookings (Requested / Confirmed) need an active patient and provider. */
CREATE TRIGGER dbo.trg_Appointments_ActiveParties
ON dbo.Appointments
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM inserted AS i
               JOIN dbo.Patients  AS p  ON p.PatientId   = i.PatientId
               JOIN dbo.Providers AS pr ON pr.ProviderId = i.ProviderId
               WHERE i.StatusId IN (1, 2)
                 AND (p.IsActive = 0 OR pr.IsActive = 0))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51003, N'An inactive patient or inactive provider cannot receive a new appointment.', 1;
    END;
END;
GO

/* 8.4 A completed visit note is locked: no edits, no un-completing, no delete. */
CREATE TRIGGER dbo.trg_Visits_LockWhenComplete
ON dbo.Visits
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM deleted AS d
               LEFT JOIN inserted AS i ON i.VisitId = d.VisitId
               WHERE d.IsComplete = 1
                 AND (   i.VisitId IS NULL
                      OR i.IsComplete = 0
                      OR i.AppointmentId <> d.AppointmentId
                      OR i.VisitDate     <> d.VisitDate
                      OR i.ChiefComplaint <> d.ChiefComplaint
                      OR ISNULL(i.Observations, N'')  <> ISNULL(d.Observations, N'')
                      OR ISNULL(i.TreatmentPlan, N'') <> ISNULL(d.TreatmentPlan, N'')))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51004, N'A completed visit note is locked and cannot be changed.', 1;
    END;
END;
GO

/* 8.5 Diagnoses and prescriptions of a completed visit are locked too. */
CREATE TRIGGER dbo.trg_Diagnoses_LockWhenComplete
ON dbo.Diagnoses
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM (SELECT VisitId FROM inserted UNION SELECT VisitId FROM deleted) AS x
               JOIN dbo.Visits AS v ON v.VisitId = x.VisitId
               WHERE v.IsComplete = 1)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51005, N'The diagnoses of a completed visit are locked.', 1;
    END;
END;
GO

CREATE TRIGGER dbo.trg_Prescriptions_LockWhenComplete
ON dbo.Prescriptions
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM (SELECT VisitId FROM inserted UNION SELECT VisitId FROM deleted) AS x
               JOIN dbo.Visits AS v ON v.VisitId = x.VisitId
               WHERE v.IsComplete = 1)
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51006, N'The prescriptions of a completed visit are locked.', 1;
    END;
END;
GO

/* 8.6 Payments can never exceed the invoice total. */
CREATE TRIGGER dbo.trg_Payments_NoOverpay
ON dbo.Payments
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM (SELECT DISTINCT InvoiceId FROM inserted) AS x
               WHERE (SELECT COALESCE(SUM(p.Amount), 0) FROM dbo.Payments     AS p WHERE p.InvoiceId = x.InvoiceId)
                   > (SELECT COALESCE(SUM(it.Amount), 0) FROM dbo.InvoiceItems AS it WHERE it.InvoiceId = x.InvoiceId))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51007, N'The payments would be more than the invoice total.', 1;
    END;
END;
GO

/* 8.7 Invoice items cannot be changed so that the total drops below what was already paid. */
CREATE TRIGGER dbo.trg_InvoiceItems_NotBelowPaid
ON dbo.InvoiceItems
AFTER UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (SELECT 1
               FROM (SELECT InvoiceId FROM inserted UNION SELECT InvoiceId FROM deleted) AS x
               WHERE (SELECT COALESCE(SUM(p.Amount), 0) FROM dbo.Payments     AS p  WHERE p.InvoiceId  = x.InvoiceId)
                   > (SELECT COALESCE(SUM(it.Amount), 0) FROM dbo.InvoiceItems AS it WHERE it.InvoiceId = x.InvoiceId))
    BEGIN
        ROLLBACK TRANSACTION;
        THROW 51008, N'The invoice total cannot be lower than the amount already paid.', 1;
    END;
END;
GO

/* =====================================================================
   9. Views used by the C# data layer and the reports
   ===================================================================== */

/* Total, paid, balance and status are calculated here, never stored. */
CREATE VIEW dbo.vw_InvoiceSummary
AS
SELECT  i.InvoiceId,
        i.InvoiceNumber,
        i.AppointmentId,
        a.PatientId,
        p.FullName                AS PatientName,
        a.ProviderId,
        i.InvoiceDate,
        t.Total                   AS TotalAmount,
        pay.Paid                  AS AmountPaid,
        t.Total - pay.Paid        AS Balance,
        CASE WHEN t.Total > 0 AND pay.Paid >= t.Total THEN N'Paid'
             WHEN pay.Paid = 0                         THEN N'Unpaid'
             ELSE N'Partially Paid' END AS Status
FROM dbo.Invoices AS i
JOIN dbo.Appointments AS a ON a.AppointmentId = i.AppointmentId
JOIN dbo.Patients     AS p ON p.PatientId     = a.PatientId
CROSS APPLY (SELECT COALESCE(SUM(it.Amount), 0) AS Total FROM dbo.InvoiceItems AS it WHERE it.InvoiceId = i.InvoiceId) AS t
CROSS APPLY (SELECT COALESCE(SUM(py.Amount), 0) AS Paid  FROM dbo.Payments     AS py WHERE py.InvoiceId = i.InvoiceId) AS pay;
GO

/* One row per appointment with the names a screen needs. IsLate = checked in after the start time. */
CREATE VIEW dbo.vw_AppointmentDetails
AS
SELECT  a.AppointmentId,
        a.PatientId,
        p.PatientNumber,
        p.FullName   AS PatientName,
        a.ProviderId,
        u.FullName   AS ProviderName,
        pr.Specialty,
        a.TypeId,
        t.TypeName,
        a.StatusId,
        s.StatusName,
        a.StartTime,
        a.EndTime,
        a.ReasonForVisit,
        a.CancellationReason,
        a.CheckInTime,
        CAST(CASE WHEN a.CheckInTime IS NOT NULL AND a.CheckInTime > a.StartTime THEN 1 ELSE 0 END AS bit) AS IsLate,
        a.CreatedByUserId
FROM dbo.Appointments        AS a
JOIN dbo.Patients            AS p  ON p.PatientId   = a.PatientId
JOIN dbo.Providers           AS pr ON pr.ProviderId = a.ProviderId
JOIN dbo.Users               AS u  ON u.UserId      = pr.UserId
JOIN dbo.AppointmentTypes    AS t  ON t.TypeId      = a.TypeId
JOIN dbo.AppointmentStatuses AS s  ON s.StatusId    = a.StatusId;
GO

PRINT 'ClinicDB schema created.';
GO
