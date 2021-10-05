using System;
using VthlLibrary.Vcon.Messages.Response;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class UnsubscribeResponseEventArgs : EventArgs
    {
        public UnsubscribeResponse UnsubscribeResponse { get; private set; }

        public UnsubscribeResponseEventArgs(UnsubscribeResponse unsubscribeResponse)
        {
            UnsubscribeResponse = unsubscribeResponse;
        }
    }
}
