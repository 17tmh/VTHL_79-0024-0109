using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class UnsubscribeResponseEventArgs : EventArgs
    {
        public VconUnsubscribeResponse UnsubscribeResponse { get; private set; }

        public UnsubscribeResponseEventArgs(VconUnsubscribeResponse unsubscribeResponse)
        {
            UnsubscribeResponse = unsubscribeResponse;
        }
    }
}
