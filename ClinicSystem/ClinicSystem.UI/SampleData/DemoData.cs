using System;

namespace ClinicSystem.UI
{
    /// <summary>
    /// Fictional demo rows so the screens have something to show.
    /// UI only: later phases replace these calls with real data.
    /// </summary>
    public static class DemoData
    {
        private static string Day(int offset)
        {
            return DateTime.Today.AddDays(offset).ToString("MM/dd/yyyy");
        }

        public static object[][] Patients()
        {
            return new object[][]
            {
                new object[] { "P-0001", "Maria Santos", "03/14/1990", "0917 000 0001", "Rosa Santos, 0917 000 1001", "Active" },
                new object[] { "P-0002", "Juan Dela Cruz", "07/22/1985", "0917 000 0002", "Ana Dela Cruz, 0917 000 1002", "Active" },
                new object[] { "P-0003", "Ana Reyes", "12/02/2001", "0917 000 0003", "Luis Reyes, 0917 000 1003", "Active" },
                new object[] { "P-0004", "Carlo Mendoza", "05/30/1978", "0917 000 0004", "Nina Mendoza, 0917 000 1004", "Active" },
                new object[] { "P-0005", "Liza Fernandez", "09/09/1995", "0917 000 0005", "Ben Fernandez, 0917 000 1005", "Active" },
                new object[] { "P-0006", "Mark Villanueva", "01/17/2010", "0917 000 0006", "Joy Villanueva, 0917 000 1006", "Active" },
                new object[] { "P-0007", "Grace Ramos", "04/25/1969", "0917 000 0007", "Paul Ramos, 0917 000 1007", "Inactive" },
                new object[] { "P-0008", "Paolo Garcia", "08/11/1999", "0917 000 0008", "Tess Garcia, 0917 000 1008", "Active" },
            };
        }

        public static object[][] Providers()
        {
            return new object[][]
            {
                new object[] { "Dr. Sample One", "General Medicine", "0917 100 0001", "30 minutes", "Mon - Fri, 9:00 AM - 5:00 PM", "Active" },
                new object[] { "Dr. Sample Two", "Pediatrics", "0917 100 0002", "30 minutes", "Mon - Sat, 9:00 AM - 3:00 PM", "Active" },
                new object[] { "Dr. Sample Three", "Dermatology", "0917 100 0003", "45 minutes", "Tue, Thu, 10:00 AM - 4:00 PM", "Inactive" },
            };
        }

        public static object[][] Users()
        {
            return new object[][]
            {
                new object[] { "Admin User", "admin", "Administrator", "Active" },
                new object[] { "Front Desk User", "frontdesk1", "Receptionist", "Active" },
                new object[] { "Dr. Sample One", "dr.sample1", "Provider", "Active" },
                new object[] { "Dr. Sample Two", "dr.sample2", "Provider", "Active" },
                new object[] { "Former Staff", "formerstaff", "Receptionist", "Inactive" },
            };
        }

        /// <summary>Date, Time, Patient, Provider, Type, Status.</summary>
        public static object[][] Appointments()
        {
            return new object[][]
            {
                new object[] { Day(0), "09:00 AM", "Maria Santos", "Dr. Sample One", "Consultation", "Completed" },
                new object[] { Day(0), "09:30 AM", "Juan Dela Cruz", "Dr. Sample One", "Follow-up", "In Progress" },
                new object[] { Day(0), "10:00 AM", "Ana Reyes", "Dr. Sample Two", "Check-up", "Checked In" },
                new object[] { Day(0), "11:00 AM", "Liza Fernandez", "Dr. Sample Two", "Consultation", "Confirmed" },
                new object[] { Day(1), "09:00 AM", "Carlo Mendoza", "Dr. Sample One", "Consultation", "Confirmed" },
                new object[] { Day(1), "10:30 AM", "Mark Villanueva", "Dr. Sample Two", "Follow-up", "Requested" },
                new object[] { Day(-1), "02:00 PM", "Grace Ramos", "Dr. Sample Two", "Consultation", "Cancelled" },
                new object[] { Day(-1), "03:00 PM", "Paolo Garcia", "Dr. Sample One", "Check-up", "No Show" },
            };
        }

        /// <summary>Time, Patient, Provider, Type, Status, Arrival.</summary>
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

        /// <summary>Date, Patient, Note status.</summary>
        public static object[][] Visits()
        {
            return new object[][]
            {
                new object[] { Day(0), "Maria Santos", "Complete" },
                new object[] { Day(0), "Juan Dela Cruz", "Draft" },
                new object[] { Day(-7), "Ana Reyes", "Complete" },
                new object[] { Day(-14), "Carlo Mendoza", "Complete" },
                new object[] { Day(-21), "Liza Fernandez", "Complete" },
            };
        }

        /// <summary>Invoice, Patient, Date, Total, Paid, Balance, Status.</summary>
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

        /// <summary>Description, Amount for one invoice (sample).</summary>
        public static object[][] Charges(string invoiceNo)
        {
            switch (invoiceNo)
            {
                case "INV-0001":
                    return new object[][] { new object[] { "Consultation fee", "\u20B11,000.00" }, new object[] { "Medical certificate", "\u20B1500.00" } };
                case "INV-0002":
                    return new object[][] { new object[] { "Consultation fee", "\u20B11,200.00" }, new object[] { "Minor procedure", "\u20B11,000.00" } };
                case "INV-0003":
                    return new object[][] { new object[] { "Consultation fee", "\u20B1800.00" } };
                default:
                    return new object[][] { new object[] { "Consultation fee", "\u20B11,200.00" }, new object[] { "Follow-up visit", "\u20B1600.00" } };
            }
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

        public static object[][] VisitHistory()
        {
            return new object[][]
            {
                new object[] { Day(0), "Dr. Sample One", "Sample diagnosis A" },
                new object[] { Day(-30), "Dr. Sample One", "Sample diagnosis B" },
            };
        }

        public static object[][] WeeklyHours()
        {
            return new object[][]
            {
                new object[] { true, "Monday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM" },
                new object[] { true, "Tuesday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM" },
                new object[] { true, "Wednesday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM" },
                new object[] { true, "Thursday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM" },
                new object[] { true, "Friday", "09:00 AM", "05:00 PM", "12:00 PM", "01:00 PM" },
                new object[] { false, "Saturday", "-", "-", "-", "-" },
                new object[] { false, "Sunday", "-", "-", "-", "-" },
            };
        }

        public static object[][] AppointmentTypes()
        {
            return new object[][]
            {
                new object[] { "Consultation", "30" },
                new object[] { "Follow-up", "15" },
                new object[] { "Check-up", "45" },
            };
        }

        public static object[][] BlockedTime()
        {
            return new object[][]
            {
                new object[] { Day(7), Day(8), "Leave" },
            };
        }

        public static object[][] ReportRows(string type)
        {
            switch (type)
            {
                case "Cancellations and no-shows":
                    return new object[][]
                    {
                        new object[] { Day(-1), "Dr. Sample One", "No Show", "1" },
                        new object[] { Day(-1), "Dr. Sample Two", "Cancelled", "2" },
                        new object[] { Day(-2), "Dr. Sample Two", "Cancelled", "1" },
                        new object[] { Day(-3), "Dr. Sample One", "No Show", "1" },
                    };
                case "Visit counts":
                    return new object[][]
                    {
                        new object[] { Day(-1), "Dr. Sample One", "Consultation", "9" },
                        new object[] { Day(-1), "Dr. Sample One", "Follow-up", "4" },
                        new object[] { Day(-1), "Dr. Sample Two", "Check-up", "6" },
                        new object[] { Day(-2), "Dr. Sample Two", "Consultation", "8" },
                    };
                case "Billing totals":
                    return new object[][]
                    {
                        new object[] { Day(-1), "12", "\u20B118,400.00", "\u20B116,900.00" },
                        new object[] { Day(-2), "10", "\u20B115,200.00", "\u20B113,700.00" },
                        new object[] { Day(-3), "9", "\u20B113,100.00", "\u20B113,100.00" },
                    };
                default:
                    return new object[][]
                    {
                        new object[] { Day(-1), "Dr. Sample One", "Completed", "10" },
                        new object[] { Day(-1), "Dr. Sample One", "No Show", "1" },
                        new object[] { Day(-1), "Dr. Sample Two", "Completed", "7" },
                        new object[] { Day(-1), "Dr. Sample Two", "Cancelled", "2" },
                    };
            }
        }

        public static string[] ReportHeaders(string type)
        {
            switch (type)
            {
                case "Visit counts": return new[] { "Date", "Provider", "Appointment Type", "Visits" };
                case "Billing totals": return new[] { "Date", "Invoices", "Total Billed", "Total Paid" };
                default: return new[] { "Date", "Provider", "Status", "Count" };
            }
        }
    }
}
