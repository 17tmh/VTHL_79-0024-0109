using System;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.Messages.Nested;
using VthlLibrary.Vcon.VconEventArgs;

namespace Vcon
{
    public class CompleteResponse
    {
        public ObjectAccess Data { get; private set; }
        public Int64 Timestamp { get; private set; }
        public String SessionId { get; private set; }
        public UInt32 SubscriptionId { get; set; }

        public CompleteResponse(ObjectAccess data, long timestamp, string sessionId, uint subscriptionId)
        {
            Data = data;
            Timestamp = timestamp;
            SessionId = sessionId;
            SubscriptionId = subscriptionId;
        }
    }

}
