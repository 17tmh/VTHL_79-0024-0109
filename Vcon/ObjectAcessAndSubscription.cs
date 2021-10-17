using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Nested;

namespace Vcon
{
    public class ObjectAcessAndSubscription
    {
        public ObjectAccess ObjectAccess { get; private set; }
        public Subscription Subscription { get; private set; }
        public Int64 Timestamp { get; private set; }

        public ObjectAcessAndSubscription(ObjectAccess objectAccess, Subscription subscription, Int64 timestamp)
        {
            ObjectAccess = objectAccess;
            Subscription = subscription;
            Timestamp = timestamp;
        }

    }
}
