using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ClinicSystem.UI.Data
{
    public enum AppointmentStatus
    {
        Requested = 1,
        Confirmed = 2,
        CheckedIn = 3,
        InProgress = 4,
        Completed = 5,
        Cancelled = 6,
        NoShow = 7
    }
}
