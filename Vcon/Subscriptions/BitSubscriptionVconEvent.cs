using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vcon.Subscriptions
{
    public class BitSubscriptionVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public BitSubscription MySubscription { get; }

        public BitSubscriptionVconEvent(Int64 timeKey, BitSubscription mySubscription)
        {
            TimeKey = timeKey;
            MySubscription = mySubscription;
        }
    }
}
