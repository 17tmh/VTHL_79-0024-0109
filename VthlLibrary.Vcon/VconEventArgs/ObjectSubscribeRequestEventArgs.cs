using System;
using VthlLibrary.Vcon.Messages.Request;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class ObjectSubscribeRequestEventArgs : EventArgs
    {
        public ObjectSubscribeRequest ObjectSubscribeRequest { get; private set; }

        public ObjectSubscribeRequestEventArgs(ObjectSubscribeRequest objectSubscribeRequest)
        {
            ObjectSubscribeRequest = objectSubscribeRequest;
        }
    }
}
