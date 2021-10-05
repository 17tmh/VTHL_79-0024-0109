using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class SubscribeRequestEventArgs : EventArgs
    {
        public ObjectSubscribeRequest SubscribeRequest { get; private set; }

        public SubscribeRequestEventArgs(ObjectSubscribeRequest subscribeRequest)
        {
            SubscribeRequest = subscribeRequest;
        }
    }
}
