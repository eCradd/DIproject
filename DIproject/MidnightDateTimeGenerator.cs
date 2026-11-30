using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIproject
{
    public class MidnightDateTimeGenerator : IDateTimeGenerator
    {
        public DateTime GetLogDateTime()
        {
            DateTime now = DateTime.Now;

            //making the date
            //.now returns current data
            return new DateTime(now.Year, now.Month, now.Day, 0, 0, 0);
        }
    }
}
