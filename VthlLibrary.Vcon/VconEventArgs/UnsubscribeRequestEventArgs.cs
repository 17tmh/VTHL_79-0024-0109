using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class UnsubscribeRequestEventArgs : EventArgs
    {
        public VconUnsubscribeRequest UnsubscribeRequest { get; private set; }

        public UnsubscribeRequestEventArgs(VconUnsubscribeRequest unsubscribeRequest)
        {
            UnsubscribeRequest = unsubscribeRequest;
        }
    }
}
