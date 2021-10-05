using System;
using VthlLibrary.Vcon;
using VthlLibrary.Vcon.Messages;
using VthlLibrary.Vcon.Messages.Nested;
using VthlLibrary.Vcon.VconEventArgs;


namespace Vcon
{
    public class Subscription
    {
        public ObjectAccess DataAccess { get; private set; }
        public UInt32 Period { get; private set; }                // in ms
        public String SessionId { get; private set; }
        public UInt32 Id { get; private set; }
        public bool Removed { get; private set; }

        public Subscription(ObjectAccess dataAccess, UInt32 period, String sessionId)
        {
            DataAccess = dataAccess;
            Period = period;
            SessionId = sessionId;
            Removed = false;
        }

        public void SetId(UInt32 id)
        {
            Id = id;
        }

        public void Remove()
        {
            Removed = true;
        }
    }
}
