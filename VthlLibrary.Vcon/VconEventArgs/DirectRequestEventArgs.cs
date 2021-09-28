using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class DirectRequestEventArgs : EventArgs
    {
        public VconDirectRequest DirectRequest { get; private set; }

        public DirectRequestEventArgs(VconDirectRequest directRequest)
        {
            DirectRequest = directRequest;
        }
    }
}
