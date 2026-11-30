using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIproject
{
    public class TraceLogger : ILogger
    {
        public void LogMessage(string message, IDateTimeGenerator dt)
        {
            Debug.WriteLine($"{message} at {dt.GetLogDateTime()}");
        }
    }
}
