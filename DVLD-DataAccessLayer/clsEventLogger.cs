using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace DVLD.DataAccessLayer
{
    public class clsEventLogger
    {
        public static void LogError(Exception ex)
        {
                EventLog.WriteEntry("DVLD", ex.ToString(), EventLogEntryType.Error);
        }

    }
}
