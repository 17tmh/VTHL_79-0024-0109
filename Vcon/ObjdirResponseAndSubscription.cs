using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Hs4;

namespace Vcon
{
    public class ObjdirResponseAndSubscription
    {
        public ObjDirResponse ObjdirResponse { get; private set; }
        public Subscription Subscription { get; private set; }
        public Int64 Timestamp { get; private set; }

        public ObjdirResponseAndSubscription(ObjDirResponse objdirResponse, Subscription subscription, Int64 timestamp)
        {
            ObjdirResponse = objdirResponse;
            Subscription = subscription;
            Timestamp = timestamp;
        }
    }
}
