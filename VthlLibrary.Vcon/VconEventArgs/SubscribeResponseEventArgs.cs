using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class SubscribeResponseEventArgs : EventArgs
    {
        public SubscribeResponse SubscribeResponse { get; private set; }

        public SubscribeResponseEventArgs(SubscribeResponse subscribeResponse)
        {
            SubscribeResponse = subscribeResponse;
        }
    }
}
