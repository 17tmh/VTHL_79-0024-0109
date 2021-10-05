using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class DirectRequestEventArgs : EventArgs
    {
        public ObjectRequest DirectRequest { get; private set; }

        public DirectRequestEventArgs(ObjectRequest directRequest)
        {
            DirectRequest = directRequest;
        }
    }
}
