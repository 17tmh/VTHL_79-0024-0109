using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon.Subscriptions
{
    public class OjbectSubscriptionVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public ObjectSubscription MyCreator { get; }

        public OjbectSubscriptionVconEvent(long timeKey, ObjectSubscription myCreator)
        {
            TimeKey = timeKey;
            MyCreator = myCreator;
        }
    }
}
