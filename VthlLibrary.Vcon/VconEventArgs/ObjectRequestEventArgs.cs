using System;
using VthlLibrary.Vcon.Messages.Request;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class ObjectRequestEventArgs : EventArgs
    {
        public ObjectRequest ObjectRequest { get; private set; }

        public ObjectRequestEventArgs(ObjectRequest objectRequest)
        {
            ObjectRequest = objectRequest;
        }
    }
}
