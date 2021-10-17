using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.VconEvents
{
    public class BitSubscription
    {
        public string SubscriptionId { get; }
        public UInt32 Period { get; }
        public SubscriptionManager MyManager { get; }

        public BitAccess BitAccess { get; }
    }
}
