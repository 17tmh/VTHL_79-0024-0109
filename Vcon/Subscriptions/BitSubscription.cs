using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Subscriptions
{
    public class BitSubscription
    {
        public string SubscriptionId { get; }
        public UInt32 Period { get; }
        public SubscriptionManager MyManager { get; }

        public BitAccess BitAccess { get; }
        public BitSubscriptionVconEvent NextBitSubscriptionVconEvent { get; private set; }

        public BitSubscription(string subscriptionId, uint period, SubscriptionManager myManager, BitAccess bitAccess)
        {
            SubscriptionId = subscriptionId;
            Period = period;
            MyManager = myManager;
            BitAccess = bitAccess;
            NextBitSubscriptionVconEvent = new BitSubscriptionVconEvent(DateTime.Now.ToFileTime(), this); ;
        }

        public void UpdateNextBitSubscriptionVconEvent()
        {
            NextBitSubscriptionVconEvent = new BitSubscriptionVconEvent(DateTime.FromFileTime(NextBitSubscriptionVconEvent.TimeKey).AddMilliseconds(Period).ToFileTime(), this);
        }
    }
}
