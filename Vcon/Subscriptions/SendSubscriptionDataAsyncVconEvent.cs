using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vcon.Subscriptions
{
    public class SendSubscriptionDataAsyncVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public SubscriptionManager MyManager { get; }

        public SendSubscriptionDataAsyncVconEvent(Int64 timeKey, SubscriptionManager myManager)
        {
            TimeKey = timeKey;
            MyManager = myManager;
        }
    }
}
