/* =====================================================================
   Clinic Appointment and Patient Records System
   03_integrity_tests.sql  -  proves that the database rules work

   Run after 01_schema.sql and 02_seed.sql. Every "T" test tries to break a
   rule and PASSES when the database refuses. The "P" tests check that valid
   work is accepted and that calculated values are right.
   Expected result: all lines start with PASS and the summary shows 0 failed.
   Tests change nothing permanent (a test booking is deleted again).
   ===================================================================== */
USE ClinicDB;
GO
SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;   -- required for filtered indexes and indexed computed columns
SET ANSI_NULLS ON;
GO

DECLARE @pass int = 0, @fail int = 0;
DECLARE @t0  datetime2(0) = CAST(CAST(SYSDATETIME() AS date) AS datetime2(0));
DECLARE @tp2 datetime2(0) = DATEADD(DAY, 2, @t0);
DECLARE @tp7 datetime2(0) = DATEADD(DAY, 7, @t0);

PRINT N'--- Rules that must be refused ---';

/* T01: double booking: overlapping time for the same provider is rejected */
BEGIN TRY
    INSERT INTO dbo.Appointments (PatientId, ProviderId, TypeId, StatusId, StartTime, EndTime, CreatedByUserId) VALUES (5, 1, 1, 2, DATEADD(MINUTE, 555, @t0), DATEADD(MINUTE, 585, @t0), 2);
    PRINT N'FAIL  T01 double booking: overlapping time for the same provider is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51001
    BEGIN PRINT N'PASS  T01 double booking: overlapping time for the same provider is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T01 double booking: overlapping time for the same provider is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T02: double booking: same provider and same start time is rejected */
BEGIN TRY
    INSERT INTO dbo.Appointments (PatientId, ProviderId, TypeId, StatusId, StartTime, EndTime, CreatedByUserId) VALUES (5, 1, 1, 2, DATEADD(MINUTE, 540, @t0), DATEADD(MINUTE, 570, @t0), 2);
    PRINT N'FAIL  T02 double booking: same provider and same start time is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 2601 OR ERROR_NUMBER() = 2627 OR ERROR_NUMBER() = 51001
    BEGIN PRINT N'PASS  T02 double booking: same provider and same start time is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T02 double booking: same provider and same start time is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T03: booking inside the provider''s blocked time is rejected */
BEGIN TRY
    INSERT INTO dbo.Appointments (PatientId, ProviderId, TypeId, StatusId, StartTime, EndTime, CreatedByUserId) VALUES (5, 1, 1, 2, DATEADD(MINUTE, 600, @tp7), DATEADD(MINUTE, 630, @tp7), 2);
    PRINT N'FAIL  T03 booking inside the provider''s blocked time is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51002
    BEGIN PRINT N'PASS  T03 booking inside the provider''s blocked time is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T03 booking inside the provider''s blocked time is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T04: booking for an inactive patient is rejected */
BEGIN TRY
    INSERT INTO dbo.Appointments (PatientId, ProviderId, TypeId, StatusId, StartTime, EndTime, CreatedByUserId) VALUES (7, 2, 1, 2, DATEADD(MINUTE, 600, @tp2), DATEADD(MINUTE, 630, @tp2), 2);
    PRINT N'FAIL  T04 booking for an inactive patient is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51003
    BEGIN PRINT N'PASS  T04 booking for an inactive patient is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T04 booking for an inactive patient is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T05: booking with an inactive provider is rejected */
BEGIN TRY
    INSERT INTO dbo.Appointments (PatientId, ProviderId, TypeId, StatusId, StartTime, EndTime, CreatedByUserId) VALUES (1, 3, 1, 2, DATEADD(MINUTE, 660, @tp2), DATEADD(MINUTE, 690, @tp2), 2);
    PRINT N'FAIL  T05 booking with an inactive provider is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51003
    BEGIN PRINT N'PASS  T05 booking with an inactive provider is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T05 booking with an inactive provider is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T06: cancelling without a reason is rejected */
BEGIN TRY
    UPDATE dbo.Appointments SET StatusId = 6 WHERE AppointmentId = 5;
    PRINT N'FAIL  T06 cancelling without a reason is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 547
    BEGIN PRINT N'PASS  T06 cancelling without a reason is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T06 cancelling without a reason is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T07: checked-in status without a check-in time is rejected */
BEGIN TRY
    UPDATE dbo.Appointments SET StatusId = 3 WHERE AppointmentId = 6;
    PRINT N'FAIL  T07 checked-in status without a check-in time is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 547
    BEGIN PRINT N'PASS  T07 checked-in status without a check-in time is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T07 checked-in status without a check-in time is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T08: editing a completed visit note is rejected */
BEGIN TRY
    UPDATE dbo.Visits SET ChiefComplaint = N'changed' WHERE VisitId = 1;
    PRINT N'FAIL  T08 editing a completed visit note is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51004
    BEGIN PRINT N'PASS  T08 editing a completed visit note is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T08 editing a completed visit note is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T09: re-opening a completed visit note is rejected */
BEGIN TRY
    UPDATE dbo.Visits SET IsComplete = 0, CompletedAt = NULL WHERE VisitId = 1;
    PRINT N'FAIL  T09 re-opening a completed visit note is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51004
    BEGIN PRINT N'PASS  T09 re-opening a completed visit note is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T09 re-opening a completed visit note is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T10: adding a diagnosis to a completed visit is rejected */
BEGIN TRY
    INSERT INTO dbo.Diagnoses (VisitId, Description) VALUES (1, N'late addition');
    PRINT N'FAIL  T10 adding a diagnosis to a completed visit is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51005
    BEGIN PRINT N'PASS  T10 adding a diagnosis to a completed visit is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T10 adding a diagnosis to a completed visit is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T11: adding a prescription to a completed visit is rejected */
BEGIN TRY
    INSERT INTO dbo.Prescriptions (VisitId, MedicationName) VALUES (1, N'late addition');
    PRINT N'FAIL  T11 adding a prescription to a completed visit is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51006
    BEGIN PRINT N'PASS  T11 adding a prescription to a completed visit is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T11 adding a prescription to a completed visit is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T12: a payment larger than the balance is rejected */
BEGIN TRY
    INSERT INTO dbo.Payments (InvoiceId, Amount, Method, ReceivedByUserId) VALUES (3, 9999.00, N'Cash', 2);
    PRINT N'FAIL  T12 a payment larger than the balance is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51007
    BEGIN PRINT N'PASS  T12 a payment larger than the balance is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T12 a payment larger than the balance is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T13: a zero or negative payment is rejected */
BEGIN TRY
    INSERT INTO dbo.Payments (InvoiceId, Amount, Method, ReceivedByUserId) VALUES (3, -50.00, N'Cash', 2);
    PRINT N'FAIL  T13 a zero or negative payment is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 547
    BEGIN PRINT N'PASS  T13 a zero or negative payment is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T13 a zero or negative payment is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T14: an unknown payment method is rejected */
BEGIN TRY
    INSERT INTO dbo.Payments (InvoiceId, Amount, Method, ReceivedByUserId) VALUES (3, 100.00, N'Cheque', 2);
    PRINT N'FAIL  T14 an unknown payment method is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 547
    BEGIN PRINT N'PASS  T14 an unknown payment method is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T14 an unknown payment method is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T15: lowering an invoice below the amount already paid is rejected */
BEGIN TRY
    UPDATE dbo.InvoiceItems SET Amount = 100.00 WHERE InvoiceId = 1 AND Description = N'Consultation';
    PRINT N'FAIL  T15 lowering an invoice below the amount already paid is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51008
    BEGIN PRINT N'PASS  T15 lowering an invoice below the amount already paid is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T15 lowering an invoice below the amount already paid is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T16: consent given without a consent date is rejected */
BEGIN TRY
    INSERT INTO dbo.Patients (FullName, DateOfBirth, ContactNumber, EmergencyContactName, EmergencyContactNumber, ConsentGiven, ConsentDate) VALUES (N'Test Patient', '2000-01-01', N'0917 000 9999', N'Test Contact', N'0917 000 9998', 1, NULL);
    PRINT N'FAIL  T16 consent given without a consent date is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 547
    BEGIN PRINT N'PASS  T16 consent given without a consent date is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T16 consent given without a consent date is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T17: a duplicate username is rejected */
BEGIN TRY
    INSERT INTO dbo.Users (RoleId, Username, PasswordHash, FullName) VALUES (2, N'admin', N'x', N'Duplicate User');
    PRINT N'FAIL  T17 a duplicate username is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 2627
    BEGIN PRINT N'PASS  T17 a duplicate username is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T17 a duplicate username is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T18: a provider profile for a non-provider user is rejected */
BEGIN TRY
    INSERT INTO dbo.Providers (UserId, Specialty) VALUES (1, N'Test');
    PRINT N'FAIL  T18 a provider profile for a non-provider user is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 51000
    BEGIN PRINT N'PASS  T18 a provider profile for a non-provider user is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T18 a provider profile for a non-provider user is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T19: a second invoice for the same appointment is rejected */
BEGIN TRY
    INSERT INTO dbo.Invoices (AppointmentId) VALUES (1);
    PRINT N'FAIL  T19 a second invoice for the same appointment is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 2627
    BEGIN PRINT N'PASS  T19 a second invoice for the same appointment is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T19 a second invoice for the same appointment is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

/* T20: a break outside working hours is rejected */
BEGIN TRY
    INSERT INTO dbo.ProviderAvailability (ProviderId, DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd, SlotMinutes) VALUES (3, 5, '09:00', '12:00', '11:00', '13:00', 30);
    PRINT N'FAIL  T20 a break outside working hours is rejected (the bad change was accepted)';
    SET @fail += 1;
END TRY
BEGIN CATCH
    IF ERROR_NUMBER() = 547
    BEGIN PRINT N'PASS  T20 a break outside working hours is rejected'; SET @pass += 1; END
    ELSE
    BEGIN PRINT N'FAIL  T20 a break outside working hours is rejected - unexpected error ' + CAST(ERROR_NUMBER() AS nvarchar(10)) + N': ' + ERROR_MESSAGE(); SET @fail += 1; END
END CATCH;

PRINT N'--- Valid work and calculated values ---';

/* P01: a valid booking in a free slot is accepted (then removed again) */
BEGIN TRY
    INSERT INTO dbo.Appointments (PatientId, ProviderId, TypeId, StatusId, StartTime, EndTime, CreatedByUserId)
    VALUES (5, 2, 1, 2, DATEADD(MINUTE, 780, @t0), DATEADD(MINUTE, 810, @t0), 2);
    DELETE FROM dbo.Appointments WHERE ProviderId = 2 AND StartTime = DATEADD(MINUTE, 780, @t0);
    PRINT N'PASS  P01 a valid booking in a free slot is accepted'; SET @pass += 1;
END TRY
BEGIN CATCH
    PRINT N'FAIL  P01 a valid booking was refused: ' + ERROR_MESSAGE(); SET @fail += 1;
END CATCH;

/* P02: a cancelled appointment frees its slot for a new booking (then removed again) */
BEGIN TRY
    INSERT INTO dbo.Appointments (PatientId, ProviderId, TypeId, StatusId, StartTime, EndTime, CreatedByUserId)
    SELECT 5, ProviderId, 1, 2, StartTime, EndTime, 2 FROM dbo.Appointments WHERE AppointmentId = 7;
    DELETE FROM dbo.Appointments WHERE AppointmentId > 13;
    PRINT N'PASS  P02 a cancelled appointment frees its slot'; SET @pass += 1;
END TRY
BEGIN CATCH
    PRINT N'FAIL  P02 the cancelled slot could not be re-booked: ' + ERROR_MESSAGE(); SET @fail += 1;
END CATCH;

/* P03: invoice status is calculated from items and payments */
IF  (SELECT Status FROM dbo.vw_InvoiceSummary WHERE InvoiceNumber = N'INV-0001') = N'Paid'
AND (SELECT Status FROM dbo.vw_InvoiceSummary WHERE InvoiceNumber = N'INV-0002') = N'Partially Paid'
AND (SELECT Status FROM dbo.vw_InvoiceSummary WHERE InvoiceNumber = N'INV-0003') = N'Unpaid'
AND (SELECT Balance FROM dbo.vw_InvoiceSummary WHERE InvoiceNumber = N'INV-0002') = 1200.00
BEGIN PRINT N'PASS  P03 invoice total, balance and status are calculated correctly'; SET @pass += 1; END
ELSE BEGIN PRINT N'FAIL  P03 invoice summary is wrong'; SET @fail += 1; END;

/* P04: patient numbers are unique and readable */
IF (SELECT PatientNumber FROM dbo.Patients WHERE PatientId = 1) = N'P-0001'
BEGIN PRINT N'PASS  P04 patient number is generated (P-0001)'; SET @pass += 1; END
ELSE BEGIN PRINT N'FAIL  P04 patient number is wrong'; SET @fail += 1; END;

/* P05: a draft note can still be edited, a completed note cannot */
BEGIN TRY
    UPDATE dbo.Visits SET Observations = N'draft edit' WHERE VisitId = 2;
    PRINT N'PASS  P05 a draft visit note can be edited'; SET @pass += 1;
END TRY
BEGIN CATCH
    PRINT N'FAIL  P05 a draft note could not be edited: ' + ERROR_MESSAGE(); SET @fail += 1;
END CATCH;

/* P06: late arrivals are flagged in the appointment view */
IF (SELECT IsLate FROM dbo.vw_AppointmentDetails WHERE AppointmentId = 3) = 1
BEGIN PRINT N'PASS  P06 a patient who checked in after the start time is flagged late'; SET @pass += 1; END
ELSE BEGIN PRINT N'FAIL  P06 late flag is wrong'; SET @fail += 1; END;

PRINT N'';
PRINT N'Summary: ' + CAST(@pass AS nvarchar(10)) + N' passed, ' + CAST(@fail AS nvarchar(10)) + N' failed.';
GO
