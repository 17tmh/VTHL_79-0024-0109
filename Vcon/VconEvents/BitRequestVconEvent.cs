using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Request;

namespace Vcon.VconEvents
{
    public class BitRequestVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public BitRequest BitRequest { get; }

        public BitRequestVconEvent(long time, BitRequest bitRequest)
        {
            TimeKey = time;
            BitRequest = bitRequest;
        }
    }
}
