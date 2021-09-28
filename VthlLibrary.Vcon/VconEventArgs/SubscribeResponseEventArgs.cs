using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class SubscribeResponseEventArgs : EventArgs
    {
        public VconSubscribeResponse SubscribeResponse { get; private set; }

        public SubscribeResponseEventArgs(VconSubscribeResponse subscribeResponse)
        {
            SubscribeResponse = subscribeResponse;
        }
    }
}
