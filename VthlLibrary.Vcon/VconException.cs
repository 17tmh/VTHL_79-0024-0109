using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VthlLibrary.Vcon
{
    public class VconException : Exception
    {
        public VconException(string message) : base(message)
        {
        }
    }
}
