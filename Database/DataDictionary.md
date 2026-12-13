# Data Dictionary and Normalization Notes

Database **ClinicDB** (SQL Server 2016 or later). Scripts: `01_schema.sql` (structure), `02_seed.sql` (demo data), `03_integrity_tests.sql` (proof that the rules work).

## 1. Changes from the first ERD

| Change | Reason |
|---|---|
| Removed `Visits.PatientId` and `Visits.ProviderId` | Both can be found through `Visits.AppointmentId -> Appointments`. Keeping them would store the same fact twice (3NF). |
| Removed `Prescriptions.ProviderId` | The prescriber is the provider of the visit's appointment. |
| Removed `Invoices.PatientId` | The patient is the patient of the invoice's appointment. |
| Removed `Invoices.TotalAmount` and `Invoices.Status` | They are calculated from `InvoiceItems` and `Payments` (view `vw_InvoiceSummary`), so they can never disagree with the real figures. |
| `money` changed to `decimal(10,2)` | Exact rounding for amounts. |
| `Appointments.CreatedByUserId` is now optional | A patient who requests an appointment without logging in has no user. |
| Added `Visits.CompletedAt` | Records when the note was locked. |
| Added `Invoices.InvoiceNumber` and `Payments.ReceiptNumber` | Numbers shown on invoices and receipts. They are computed from the id, not typed by hand. |
| `Patients.PatientNumber` is now computed | Always unique and readable (P-0001) without a separate counter. |
| Added table `ClinicSettings` | The use case *Configure clinic settings* needs somewhere to store clinic information and receipt text. |

The class diagram changes accordingly: `Invoice` has `GetTotal()`, `GetAmountPaid()`, `GetBalance()` and `GetStatus()` (calculated) instead of stored `totalAmount` and `status`.

## 2. Normalization

- **1NF:** every column holds one value; repeating groups are separate tables (`Diagnoses`, `Prescriptions`, `InvoiceItems`, `Payments`).
- **2NF:** every non-key column depends on the whole key. Tables that use a single surrogate key are 2NF by definition; `ProviderAvailability` also has the natural key (`ProviderId`, `DayOfWeek`) and all its columns depend on both parts.
- **3NF:** no non-key column depends on another non-key column. Derived or duplicated facts were removed (section 1). Lookups (`Roles`, `AppointmentTypes`, `AppointmentStatuses`) hold the descriptive data once.
- **Deliberate exception:** `Appointments.EndTime` is stored. It is a snapshot of `StartTime` plus the type's duration at booking time, so old appointments keep their length when a type's duration changes later, and it makes the overlap check simple and fast.

## 3. Keys, relationships and delete policy

| Parent (1) | Child | Foreign key | Child side |
|---|---|---|---|
| Roles | Users | RoleId | 0..* (many) |
| Users | Providers | UserId | 0..1 (at most one) |
| Users | AccessLogs | UserId | 0..* (many) |
| Patients | AccessLogs | PatientId | 0..* (many) |
| Providers | ProviderAvailability | ProviderId | 0..* (many) |
| Providers | ProviderBlockedTime | ProviderId | 0..* (many) |
| Patients | PatientProfiles | PatientId | 0..1 (at most one) |
| Patients | Appointments | PatientId | 0..* (many) |
| Providers | Appointments | ProviderId | 0..* (many) |
| AppointmentTypes | Appointments | TypeId | 0..* (many) |
| AppointmentStatuses | Appointments | StatusId | 0..* (many) |
| Users | Appointments | CreatedByUserId | 0..* (many) |
| Appointments | Visits | AppointmentId | 0..1 (at most one) |
| Visits | Diagnoses | VisitId | 0..* (many) |
| Visits | Prescriptions | VisitId | 0..* (many) |
| Appointments | Invoices | AppointmentId | 0..1 (at most one) |
| Invoices | InvoiceItems | InvoiceId | 0..* (many) |
| Invoices | Payments | InvoiceId | 0..* (many) |
| Users | Payments | ReceivedByUserId | 0..* (many) |

There are **no cascading deletes**. Clinical and billing rows are kept for the record; users, providers and patients are marked inactive instead of deleted.

## 4. Business rules enforced by the database

| Rule | Enforced by |
|---|---|
| A provider cannot have two active appointments that overlap | Unique filtered index `UX_Appointments_ProviderSlot` and trigger `trg_Appointments_NoConflict` (with `UPDLOCK, HOLDLOCK` so two receptionists cannot book the same time at once) |
| No booking during blocked time | Trigger `trg_Appointments_NoConflict` |
| No new booking for an inactive patient or provider | Trigger `trg_Appointments_ActiveParties` |
| Cancelling needs a reason | CHECK `CK_Appointments_CancelReason` |
| Checked In / In Progress / Completed need a check-in time | CHECK `CK_Appointments_CheckIn` |
| A completed visit note, its diagnoses and prescriptions are locked | Triggers `trg_Visits_LockWhenComplete`, `trg_Diagnoses_LockWhenComplete`, `trg_Prescriptions_LockWhenComplete` |
| Payments never exceed the invoice total; the total never drops below what was paid | Triggers `trg_Payments_NoOverpay`, `trg_InvoiceItems_NotBelowPaid` |
| Amounts are positive; payment method is one of four | CHECK `CK_InvoiceItems_Amount`, `CK_Payments_Amount`, `CK_Payments_Method` |
| Consent and consent date go together | CHECK `CK_Patients_Consent` |
| One invoice per appointment, one visit per appointment, one profile per patient | UNIQUE constraints |
| A provider profile belongs to a user with the Provider role | Trigger `trg_Providers_UserIsProvider` |
| Working hours, breaks and slot length are valid | CHECK constraints on `ProviderAvailability` |
| Usernames, patient numbers, invoice numbers are unique | UNIQUE constraints |
| Passwords are never stored as text | `PasswordHash` holds `PBKDF2-SHA256$iterations$salt$hash` |

The C# manager classes check the same rules first so users get clear messages; the database is the safety net.

## 5. Views

| View | Purpose |
|---|---|
| `vw_InvoiceSummary` | Invoice total, amount paid, balance and status (Paid / Partially Paid / Unpaid), calculated from items and payments. |
| `vw_AppointmentDetails` | One row per appointment with patient, provider, type and status names, and an `IsLate` flag. |

## 6. Tables

### Roles

The three roles of the system.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| RoleId | int | no | PK | Fixed ids: 1 Administrator, 2 Receptionist, 3 Provider. |
| RoleName | nvarchar(30) | no | UK | Role name. |

### Users

Every person who can log in.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| UserId | int identity | no | PK | Surrogate key. |
| RoleId | int | no | FK Roles | The user's role. |
| Username | nvarchar(50) | no | UK | Login name, at least 3 characters. |
| PasswordHash | nvarchar(256) | no |  | PBKDF2-SHA256 hash with its own salt, never the password. |
| FullName | nvarchar(100) | no |  | Display name. |
| IsActive | bit | no |  | 0 = cannot log in (accounts are deactivated, not deleted). |
| CreatedAt | datetime2(0) | no |  | When the account was created. |

### ClinicSettings

Clinic information and receipt text (use case: Configure clinic settings).

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| SettingKey | nvarchar(50) | no | PK | For example ClinicName, ReceiptFooter. |
| SettingValue | nvarchar(500) | no |  | The value. |

### Providers

Profile of a user who has the Provider role.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| ProviderId | int identity | no | PK | Surrogate key. |
| UserId | int | no | FK Users, UK | One profile per user; the user must have the Provider role (trigger). |
| Specialty | nvarchar(100) | no |  | For example Pediatrics. |
| ContactNumber | nvarchar(30) | yes |  | Clinic contact number. |
| IsActive | bit | no |  | 0 = no new appointments can be booked. |

### ProviderAvailability

Weekly working hours of a provider.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| AvailabilityId | int identity | no | PK | Surrogate key. |
| ProviderId | int | no | FK Providers | The provider. |
| DayOfWeek | tinyint | no | UK (with ProviderId) | 0 = Sunday ... 6 = Saturday. |
| StartTime | time(0) | no |  | Start of the working day. |
| EndTime | time(0) | no |  | End of the working day (after StartTime). |
| BreakStart | time(0) | yes |  | Break start (both break columns are filled or both empty). |
| BreakEnd | time(0) | yes |  | Break end (inside the working hours). |
| SlotMinutes | int | no |  | Length of one bookable slot, 5 to 240 minutes. |

### ProviderBlockedTime

Time a provider cannot be booked (leave, meetings).

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| BlockId | int identity | no | PK | Surrogate key. |
| ProviderId | int | no | FK Providers | The provider. |
| StartTime | datetime2(0) | no |  | Start of the blocked period. |
| EndTime | datetime2(0) | no |  | End of the blocked period (after StartTime). |
| Reason | nvarchar(200) | yes |  | Why the time is blocked. |

### Patients

Patient demographics, emergency contact and consent.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| PatientId | int identity | no | PK | Surrogate key. |
| PatientNumber | computed (persisted) | no | UK | Readable number built from PatientId: P-0001, P-0002, ... |
| FullName | nvarchar(100) | no |  | Full name. |
| DateOfBirth | date | no |  | Not in the future. |
| ContactNumber | nvarchar(30) | no |  | Patient contact number. |
| EmergencyContactName | nvarchar(100) | no |  | Emergency contact. |
| EmergencyContactNumber | nvarchar(30) | no |  | Emergency contact number. |
| ConsentGiven | bit | no |  | Patient agreed to keep a clinical record. |
| ConsentDate | date | yes |  | Required when ConsentGiven = 1, empty otherwise. |
| IsActive | bit | no |  | 0 = inactive (hidden from new bookings; history is kept). |

### PatientProfiles

Clinical background of a patient (optional, one per patient).

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| ProfileId | int identity | no | PK | Surrogate key. |
| PatientId | int | no | FK Patients, UK | The patient. |
| Allergies | nvarchar(500) | yes |  | Shown as a warning in the visit note. |
| MedicalHistory | nvarchar(1000) | yes |  | Free text. |
| Notes | nvarchar(1000) | yes |  | Free text. |

### AccessLogs

Audit trail: who looked at which patient record (optional).

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| LogId | int identity | no | PK | Surrogate key. |
| UserId | int | no | FK Users | Who. |
| PatientId | int | no | FK Patients | Which patient record. |
| Action | nvarchar(50) | no |  | For example Viewed profile. |
| AccessTime | datetime2(0) | no |  | When. |

### AppointmentTypes

Kinds of appointment with their length and default fee.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| TypeId | int identity | no | PK | Surrogate key. |
| TypeName | nvarchar(50) | no | UK | Consultation, Follow-up, Check-up. |
| DurationMinutes | int | no |  | 5 to 480 minutes. |
| DefaultFee | decimal(10,2) | no |  | Suggested charge, 0 or more. |

### AppointmentStatuses

The appointment life cycle.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| StatusId | int | no | PK | Fixed ids. 1-5 hold the time slot, 6-7 release it. |
| StatusName | nvarchar(30) | no | UK | Requested, Confirmed, Checked In, In Progress, Completed, Cancelled, No Show. |

### Appointments

A booked time with a provider.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| AppointmentId | int identity | no | PK | Surrogate key. |
| PatientId | int | no | FK Patients | Who is seen. |
| ProviderId | int | no | FK Providers | Who sees the patient. |
| TypeId | int | no | FK AppointmentTypes | Kind of appointment. |
| StatusId | int | no | FK AppointmentStatuses | Current status (default 1 Requested). |
| StartTime | datetime2(0) | no |  | Start. Unique per provider while the appointment holds the slot. |
| EndTime | datetime2(0) | no |  | Snapshot of start + type duration; must be after StartTime. |
| ReasonForVisit | nvarchar(300) | yes |  | Why the patient comes. |
| CancellationReason | nvarchar(300) | yes |  | Required when the status is Cancelled. |
| CheckInTime | datetime2(0) | yes |  | Required once the status is Checked In, In Progress or Completed. |
| CreatedByUserId | int | yes | FK Users | Staff member who booked it; empty for a patient request. |

### Visits

The clinical note of one appointment.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| VisitId | int identity | no | PK | Surrogate key. |
| AppointmentId | int | no | FK Appointments, UK | One visit per appointment. Patient and provider come from the appointment. |
| VisitDate | date | no |  | The day the visit took place. |
| ChiefComplaint | nvarchar(500) | no |  | Why the patient came. |
| Observations | nvarchar(2000) | yes |  | Findings. |
| TreatmentPlan | nvarchar(2000) | yes |  | Plan. |
| IsComplete | bit | no |  | 1 = locked (trigger). |
| CompletedAt | datetime2(0) | yes |  | Set together with IsComplete. |

### Diagnoses

Diagnoses of a visit (one visit can have several).

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| DiagnosisId | int identity | no | PK | Surrogate key. |
| VisitId | int | no | FK Visits | The visit. |
| Description | nvarchar(300) | no |  | Diagnosis text. |

### Prescriptions

Medicines prescribed in a visit (optional).

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| PrescriptionId | int identity | no | PK | Surrogate key. |
| VisitId | int | no | FK Visits | The visit. The prescriber is the visit's provider. |
| MedicationName | nvarchar(100) | no |  | Medicine. |
| Dosage | nvarchar(50) | yes |  | For example 500 mg. |
| Frequency | nvarchar(50) | yes |  | For example 3 times a day. |
| Duration | nvarchar(50) | yes |  | For example 5 days. |
| Instructions | nvarchar(300) | yes |  | Extra instructions. |

### Invoices

The bill of one appointment. Total, paid and status are calculated, not stored.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| InvoiceId | int identity | no | PK | Surrogate key. |
| InvoiceNumber | computed (persisted) | no | UK | INV-0001, INV-0002, ... |
| AppointmentId | int | no | FK Appointments, UK | One invoice per appointment. The patient comes from the appointment. |
| InvoiceDate | date | no |  | Date of the invoice (default today). |

### InvoiceItems

Charges on an invoice.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| ItemId | int identity | no | PK | Surrogate key. |
| InvoiceId | int | no | FK Invoices | The invoice. |
| Description | nvarchar(200) | no |  | What is charged. |
| Amount | decimal(10,2) | no |  | Greater than 0. |

### Payments

Money received for an invoice.

| Column | Type | Null | Key | Description |
|---|---|---|---|---|
| PaymentId | int identity | no | PK | Surrogate key. |
| ReceiptNumber | computed (persisted) | no |  | RCT-0001, RCT-0002, ... |
| InvoiceId | int | no | FK Invoices | The invoice. |
| Amount | decimal(10,2) | no |  | Greater than 0; payments never exceed the invoice total (trigger). |
| PaymentDate | date | no |  | Date received (default today). |
| Method | nvarchar(20) | no |  | Cash, Card, E-wallet or Bank transfer. |
| ReceivedByUserId | int | no | FK Users | Staff member who received the payment. |
