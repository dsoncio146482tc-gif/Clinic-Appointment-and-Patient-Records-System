using System;

namespace ClinicSystem.UI
{
    /// <summary>
    /// Fictional demo rows so the screens have something to show.
    /// Column order follows the ERD tables (Patients, Appointments, Invoices, ...).
    /// UI only: later phases replace these calls with real data.
    /// </summary>
    public static class DemoData
    {
        private static string Day(int offset)
        {
            return DateTime.Today.AddDays(offset).ToString("MM/dd/yyyy");
        }

        // ---------------- Patients (Patients + PatientProfiles) ----------------
        /// <summary>PatientNumber, FullName, DateOfBirth, ContactNumber, EmergencyContact, ConsentGiven, Status.</summary>
        public static object[][] Patients()
        {
            return new object[][]
            {
                new object[] { "P-0001", "Maria Santos", "03/14/1990", "0917 000 0001", "Rosa Santos, 0917 000 1001", "Yes", "Active" },
                new object[] { "P-0002", "Juan Dela Cruz", "07/22/1985", "0917 000 0002", "Ana Dela Cruz, 0917 000 1002", "Yes", "Active" },
                new object[] { "P-0003", "Ana Reyes", "12/02/2001", "0917 000 0003", "Luis Reyes, 0917 000 1003", "Yes", "Active" },
                new object[] { "P-0004", "Carlo Mendoza", "05/30/1978", "0917 000 0004", "Nina Mendoza, 0917 000 1004", "Yes", "Active" },
                new object[] { "P-0005", "Liza Fernandez", "09/09/1995", "0917 000 0005", "Ben Fernandez, 0917 000 1005", "Yes", "Active" },
                new object[] { "P-0006", "Mark Villanueva", "01/17/2010", "0917 000 0006", "Joy Villanueva, 0917 000 1006", "Yes", "Active" },
                new object[] { "P-0007", "Grace Ramos", "04/25/1969", "0917 000 0007", "Paul Ramos, 0917 000 1007", "Yes", "Inactive" },
                new object[] { "P-0008", "Paolo Garcia", "08/11/1999", "0917 000 0008", "Tess Garcia, 0917 000 1008", "No", "Active" },
            };
        }

        public static object[][] AppointmentHistory()
        {
            return new object[][]
            {
                new object[] { Day(0), "Dr. Sample One", "Consultation", "Completed" },
                new object[] { Day(-30), "Dr. Sample One", "Follow-up", "Completed" },
                new object[] { Day(-60), "Dr. Sample Two", "Check-up", "Cancelled" },
            };
        }

        // ---------------- Users / Providers ----------------
        /// <summary>FullName, Username, Role, Status, CreatedAt.</summary>
        public static object[][] Users()
        {
            return new object[][]
            {
                new object[] { "Admin User", "admin", "Administrator", "Active", Day(-400) },
                new object[] { "Front Desk User", "frontdesk1", "Receptionist", "Active", Day(-300) },
                new object[] { "Dr. Sample One", "dr.sample1", "Provider", "Active", Day(-250) },
                new object[] { "Dr. Sample Two", "dr.sample2", "Provider", "Active", Day(-200) },
                new object[] { "Dr. Sample Three", "dr.sample3", "Provider", "Active", Day(-150) },
                new object[] { "Former Staff", "formerstaff", "Receptionist", "Inactive", Day(-380) },
            };
        }

        /// <summary>User account (FullName), Specialty, ContactNumber, Working days, SlotMinutes, Status.</summary>
        public static object[][] Providers()
        {
            return new object[][]
            {
                new object[] { "Dr. Sample One", "General Medicine", "0917 100 0001", "Mon - Fri", "30 min", "Active" },
                new object[] { "Dr. Sample Two", "Pediatrics", "0917 100 0002", "Mon - Sat", "30 min", "Active" },
                new object[] { "Dr. Sample Three", "Dermatology", "0917 100 0003", "Tue, Thu", "30 min", "Inactive" },
            };
        }

        /// <summary>Working?, DayOfWeek, StartTime, EndTime, BreakStart, BreakEnd, SlotMinutes (ProviderAvailability).</summary>
        public static object[][] WeeklyHours()
        {
            return new object[][]
            {
                new object[] { true, "Monday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM", "30" },
                new object[] { true, "Tuesday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM", "30" },
                new object[] { true, "Wednesday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM", "30" },
                new object[] { true, "Thursday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM", "30" },
                new object[] { true, "Friday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM", "30" },
                new object[] { false, "Saturday", "-", "-", "-", "-", "-" },
                new object[] { false, "Sunday", "-", "-", "-", "-", "-" },
            };
        }

        /// <summary>StartTime, EndTime, Reason (ProviderBlockedTime).</summary>
        public static object[][] BlockedTime()
        {
            return new object[][]
            {
                new object[] { DateTime.Today.AddDays(7).ToString("MM/dd") + " 09:00 AM", DateTime.Today.AddDays(7).ToString("MM/dd") + " 05:00 PM", "Leave" },
            };
        }

        /// <summary>TypeName, DurationMinutes, DefaultFee (AppointmentTypes).</summary>
        public static object[][] AppointmentTypes()
        {
            return new object[][]
            {
                new object[] { "Consultation", "30", "\u20B1800.00" },
                new object[] { "Follow-up", "30", "\u20B1500.00" },
                new object[] { "Check-up", "60", "\u20B11,200.00" },
            };
        }

        // ---------------- Appointments ----------------
        /// <summary>Date, StartTime, EndTime, Patient, Provider, Type, Status.</summary>
        public static object[][] Appointments()
        {
            return new object[][]
            {
                new object[] { Day(0), "09:00 AM", "09:30 AM", "Maria Santos", "Dr. Sample One", "Consultation", "Completed" },
                new object[] { Day(0), "09:30 AM", "10:00 AM", "Juan Dela Cruz", "Dr. Sample One", "Follow-up", "In Progress" },
                new object[] { Day(0), "10:00 AM", "11:00 AM", "Ana Reyes", "Dr. Sample Two", "Check-up", "Checked In" },
                new object[] { Day(0), "11:00 AM", "11:30 AM", "Liza Fernandez", "Dr. Sample Two", "Consultation", "Confirmed" },
                new object[] { Day(1), "09:00 AM", "09:30 AM", "Carlo Mendoza", "Dr. Sample One", "Consultation", "Confirmed" },
                new object[] { Day(1), "10:30 AM", "11:00 AM", "Mark Villanueva", "Dr. Sample Two", "Follow-up", "Requested" },
                new object[] { Day(-1), "02:00 PM", "02:30 PM", "Grace Ramos", "Dr. Sample Two", "Consultation", "Cancelled" },
                new object[] { Day(-1), "03:00 PM", "03:30 PM", "Paolo Garcia", "Dr. Sample One", "Check-up", "No Show" },
            };
        }

        /// <summary>StartTime, Patient, Provider, Type, Status, CheckInTime.</summary>
        public static object[][] TodaySchedule()
        {
            return new object[][]
            {
                new object[] { "09:00 AM", "Maria Santos", "Dr. Sample One", "Consultation", "Completed", "08:52 AM" },
                new object[] { "09:30 AM", "Juan Dela Cruz", "Dr. Sample One", "Follow-up", "In Progress", "09:25 AM" },
                new object[] { "10:00 AM", "Ana Reyes", "Dr. Sample Two", "Check-up", "Checked In", "10:12 AM (Late)" },
                new object[] { "10:30 AM", "Carlo Mendoza", "Dr. Sample One", "Consultation", "Checked In", "10:20 AM" },
                new object[] { "11:00 AM", "Liza Fernandez", "Dr. Sample Two", "Consultation", "Confirmed", "-" },
                new object[] { "01:30 PM", "Mark Villanueva", "Dr. Sample One", "Follow-up", "Confirmed", "-" },
                new object[] { "02:00 PM", "Grace Ramos", "Dr. Sample Two", "Consultation", "Cancelled", "-" },
            };
        }

        public static object[][] WaitingQueue()
        {
            return new object[][]
            {
                new object[] { "1", "Ana Reyes", "12 min" },
                new object[] { "2", "Carlo Mendoza", "8 min" },
            };
        }

        public static object[][] Waiting()
        {
            return new object[][]
            {
                new object[] { "Ana Reyes", "12 min" },
                new object[] { "Carlo Mendoza", "8 min" },
            };
        }

        // ---------------- Visits (Visits + Diagnoses + Prescriptions) ----------------
        /// <summary>VisitDate, Patient, IsComplete (Draft / Complete).</summary>
        public static object[][] Visits()
        {
            return new object[][]
            {
                new object[] { Day(0), "Maria Santos", "Complete" },
                new object[] { Day(0), "Juan Dela Cruz", "Draft" },
                new object[] { Day(-7), "Ana Reyes", "Complete" },
                new object[] { Day(-14), "Carlo Mendoza", "Complete" },
            };
        }

        /// <summary>Diagnosis description (Diagnoses).</summary>
        public static object[][] Diagnoses()
        {
            return new object[][]
            {
                new object[] { "Sample diagnosis A" },
                new object[] { "Sample diagnosis B" },
            };
        }

        /// <summary>MedicationName, Dosage, Frequency, Duration, Instructions (Prescriptions).</summary>
        public static object[][] Prescriptions()
        {
            return new object[][]
            {
                new object[] { "Sample medicine", "500 mg", "3 times a day", "5 days", "Take after meals" },
            };
        }

        /// <summary>VisitDate, Patient, Type, Diagnosis, IsComplete.</summary>
        public static object[][] VisitHistory()
        {
            return new object[][]
            {
                new object[] { Day(0), "Maria Santos", "Consultation", "Sample diagnosis A", "Complete" },
                new object[] { Day(-7), "Ana Reyes", "Check-up", "Sample diagnosis C", "Complete" },
                new object[] { Day(-14), "Carlo Mendoza", "Consultation", "Sample diagnosis D", "Complete" },
                new object[] { Day(-30), "Maria Santos", "Follow-up", "Sample diagnosis B", "Complete" },
                new object[] { Day(-45), "Juan Dela Cruz", "Consultation", "Sample diagnosis E", "Complete" },
            };
        }

        // ---------------- Billing (Invoices + InvoiceItems + Payments) ----------------
        /// <summary>InvoiceId, Patient, InvoiceDate, TotalAmount, Paid, Balance, Status.</summary>
        public static object[][] Invoices()
        {
            return new object[][]
            {
                new object[] { "INV-0001", "Maria Santos", Day(0), "\u20B11,500.00", "\u20B11,500.00", "\u20B10.00", "Paid" },
                new object[] { "INV-0002", "Juan Dela Cruz", Day(0), "\u20B12,200.00", "\u20B11,000.00", "\u20B11,200.00", "Partially Paid" },
                new object[] { "INV-0003", "Ana Reyes", Day(-1), "\u20B1800.00", "\u20B10.00", "\u20B1800.00", "Unpaid" },
                new object[] { "INV-0004", "Carlo Mendoza", Day(-2), "\u20B11,800.00", "\u20B10.00", "\u20B11,800.00", "Unpaid" },
            };
        }

        /// <summary>Description, Amount (InvoiceItems).</summary>
        public static object[][] Charges(string invoiceNo)
        {
            switch (invoiceNo)
            {
                case "INV-0001":
                    return new object[][] { new object[] { "Consultation", "\u20B1800.00" }, new object[] { "Medical certificate", "\u20B1700.00" } };
                case "INV-0002":
                    return new object[][] { new object[] { "Consultation", "\u20B1800.00" }, new object[] { "Minor procedure", "\u20B11,400.00" } };
                case "INV-0003":
                    return new object[][] { new object[] { "Consultation", "\u20B1800.00" } };
                default:
                    return new object[][] { new object[] { "Follow-up", "\u20B1500.00" }, new object[] { "Laboratory", "\u20B11,300.00" } };
            }
        }

        /// <summary>PaymentDate, Amount, Method, ReceivedBy (Payments).</summary>
        public static object[][] Payments(string invoiceNo)
        {
            switch (invoiceNo)
            {
                case "INV-0001":
                    return new object[][] { new object[] { Day(0), "\u20B11,500.00", "Cash", "Front Desk User" } };
                case "INV-0002":
                    return new object[][] { new object[] { Day(0), "\u20B11,000.00", "Card", "Front Desk User" } };
                default:
                    return new object[0][];
            }
        }

        // ---------------- Reports ----------------
        public static string[] ReportTypes(bool includeAccessLog)
        {
            if (includeAccessLog)
                return new[] { "Daily schedule", "Cancellations and no-shows", "Visit history", "Billing totals", "Patient record access log" };
            return new[] { "Daily schedule", "Cancellations and no-shows", "Visit history", "Billing totals" };
        }

        public static string[] ReportHeaders(string type)
        {
            switch (type)
            {
                case "Cancellations and no-shows": return new[] { "Date", "Patient", "Status", "Reason" };
                case "Visit history": return new[] { "Visit Date", "Patient", "Provider", "Diagnosis" };
                case "Billing totals": return new[] { "Date", "Invoices", "Total Billed", "Total Paid" };
                case "Patient record access log": return new[] { "Access Time", "User", "Patient", "Action" };
                default: return new[] { "Start", "Patient", "Provider", "Status" };
            }
        }

        public static object[][] ReportRows(string type)
        {
            switch (type)
            {
                case "Cancellations and no-shows":
                    return new object[][]
                    {
                        new object[] { Day(-1), "Grace Ramos", "Cancelled", "Patient requested a later date" },
                        new object[] { Day(-1), "Paolo Garcia", "No Show", "-" },
                        new object[] { Day(-2), "Liza Fernandez", "Cancelled", "Provider unavailable" },
                        new object[] { Day(-3), "Mark Villanueva", "No Show", "-" },
                    };
                case "Visit history":
                    return new object[][]
                    {
                        new object[] { Day(-1), "Maria Santos", "Dr. Sample One", "Sample diagnosis A" },
                        new object[] { Day(-1), "Ana Reyes", "Dr. Sample Two", "Sample diagnosis C" },
                        new object[] { Day(-2), "Carlo Mendoza", "Dr. Sample One", "Sample diagnosis D" },
                        new object[] { Day(-3), "Juan Dela Cruz", "Dr. Sample One", "Sample diagnosis E" },
                    };
                case "Billing totals":
                    return new object[][]
                    {
                        new object[] { Day(-1), "12", "\u20B118,400.00", "\u20B116,900.00" },
                        new object[] { Day(-2), "10", "\u20B115,200.00", "\u20B113,700.00" },
                        new object[] { Day(-3), "9", "\u20B113,100.00", "\u20B113,100.00" },
                    };
                case "Patient record access log":
                    return new object[][]
                    {
                        new object[] { DateTime.Today.ToString("MM/dd/yyyy") + " 09:05 AM", "Front Desk User", "Maria Santos", "Viewed profile" },
                        new object[] { DateTime.Today.ToString("MM/dd/yyyy") + " 09:31 AM", "Dr. Sample One", "Juan Dela Cruz", "Opened visit note" },
                        new object[] { DateTime.Today.ToString("MM/dd/yyyy") + " 10:12 AM", "Front Desk User", "Ana Reyes", "Checked in" },
                        new object[] { Day(-1) + " 03:40 PM", "Front Desk User", "Paolo Garcia", "Updated consent" },
                    };
                default:
                    return new object[][]
                    {
                        new object[] { "09:00 AM", "Maria Santos", "Dr. Sample One", "Completed" },
                        new object[] { "09:30 AM", "Juan Dela Cruz", "Dr. Sample One", "In Progress" },
                        new object[] { "10:00 AM", "Ana Reyes", "Dr. Sample Two", "Checked In" },
                        new object[] { "11:00 AM", "Liza Fernandez", "Dr. Sample Two", "Confirmed" },
                    };
            }
        }
    }
}
