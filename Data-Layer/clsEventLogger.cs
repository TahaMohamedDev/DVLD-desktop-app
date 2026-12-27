using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data_Layer
{
    public class clsEventLogger
    {
        public const string sourcename = "DVLD";

        public static void LogError(Exception ex)
        {
            try
            {
                if (!EventLog.SourceExists(sourcename))
                    EventLog.CreateEventSource(sourcename, "Application");

                EventLog.WriteEntry(sourcename, ex.ToString(), EventLogEntryType.Error);
            }
            catch (Exception)
            {

            }
        }

    }
}
