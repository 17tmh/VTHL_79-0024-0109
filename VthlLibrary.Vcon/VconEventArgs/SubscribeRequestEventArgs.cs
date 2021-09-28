using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class SubscribeRequestEventArgs : EventArgs
    {
        public VconSubscribeRequest SubscribeRequest { get; private set; }

        public SubscribeRequestEventArgs(VconSubscribeRequest subscribeRequest)
        {
            SubscribeRequest = subscribeRequest;
        }
    }
}
