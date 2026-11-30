using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DIproject
{
    public interface IDateTimeGenerator
    {
        //this function is a getter for the date logs
        DateTime GetLogDateTime();
    }
}
