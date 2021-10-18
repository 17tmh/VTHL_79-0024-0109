using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vcon
{
    public interface IVconEvent
    {
        Int64 TimeKey { get; }
    }
}
