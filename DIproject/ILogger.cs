using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIproject
{
    public interface ILogger
    {

        //function logs messages to the console
        void LogMessage(string message, IDateTimeGenerator dt); //dt is "dat and time"
    }
}
