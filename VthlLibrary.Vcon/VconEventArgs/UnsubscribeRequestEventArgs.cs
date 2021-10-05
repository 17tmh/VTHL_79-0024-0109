using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class UnsubscribeRequestEventArgs : EventArgs
    {
        public UnsubscribeRequest UnsubscribeRequest { get; private set; }

        public UnsubscribeRequestEventArgs(UnsubscribeRequest unsubscribeRequest)
        {
            UnsubscribeRequest = unsubscribeRequest;
        }
    }
}
