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
        public BitSubscription MyCreator { get; }

        public BitSubscriptionVconEvent(long timeKey, BitSubscription myCreator)
        {
            TimeKey = timeKey;
            MyCreator = myCreator;
        }
    }
}
