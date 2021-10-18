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
        public SubscriptionManager SubscriptionManager { get; }

        public SendSubscriptionDataAsyncVconEvent(Int64 timeKey, SubscriptionManager subscriptionManager)
        {
            TimeKey = timeKey;
            SubscriptionManager = subscriptionManager;
        }
    }
}
