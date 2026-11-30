using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIproject
{
    public class NowDateTimeGenerator : IDateTimeGenerator
    {
        //lamnda function to get the current date and time
        public DateTime GetLogDateTime() => DateTime.Now;
    }
}
