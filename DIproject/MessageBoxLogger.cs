using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DIproject
{
    public class MessageBoxLogger : ILogger
    {
        public void LogMessage(string message, IDateTimeGenerator dt)
        {
            MessageBox.Show($"{message} at {dt.GetLogDateTime()}"); //ai helped here, makes it fancy lol
        }
    }
}
