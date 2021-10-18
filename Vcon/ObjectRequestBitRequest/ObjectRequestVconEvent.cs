using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Request;

namespace Vcon.ObjectRequestBitRequest
{
    public class ObjectRequestVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public ObjectRequest ObjectRequest { get; }

        public ObjectRequestVconEvent(long time, ObjectRequest objectRequest)
        {
            TimeKey = time;
            ObjectRequest = objectRequest;
        }

    }
}
