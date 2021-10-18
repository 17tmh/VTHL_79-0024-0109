using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Subscriptions
{
    public class ObjectSubscription
    {
        public string SubscriptionId { get; }
        public UInt32 Period { get; }
        public SubscriptionManager MyManager { get; }

        public ObjectAccess ObjectAccess { get; }
        public OjbectSubscriptionVconEvent NextObjectSubscriptionVconEvent { get; private set; }

        public ObjectSubscription(string subscriptionId, UInt32 period, SubscriptionManager myManager, ObjectAccess objectAccess)
        {
            SubscriptionId = subscriptionId;
            Period = period;
            MyManager = myManager;
            ObjectAccess = objectAccess;
            NextObjectSubscriptionVconEvent = new OjbectSubscriptionVconEvent(DateTime.Now.ToFileTime(), this);
        }

        public void UpdateNextObjectSubscriptionVconEvent()
        {
            NextObjectSubscriptionVconEvent = new OjbectSubscriptionVconEvent(DateTime.FromFileTime(NextObjectSubscriptionVconEvent.TimeKey).AddMilliseconds(Period).ToFileTime(), this);
        }

    }
}
