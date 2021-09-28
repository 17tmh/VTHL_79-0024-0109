using System;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.VconEventArgs;

namespace Vcon
{
    public class CompleteResponse
    {
        public VconObjDirFrame Data { get; private set; }
        public Int64 Timestamp { get; private set; }
        public String SessionId { get; private set; }
        public UInt32 SubscriptionId { get; set; }

        public CompleteResponse(VconObjDirFrame data, long timestamp, string sessionId, uint subscriptionId)
        {
            Data = data;
            Timestamp = timestamp;
            SessionId = sessionId;
            SubscriptionId = subscriptionId;
        }
    }

}
