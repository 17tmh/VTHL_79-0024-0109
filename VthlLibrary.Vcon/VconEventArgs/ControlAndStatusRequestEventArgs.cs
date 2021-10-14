using System;
using VthlLibrary.Vcon.Messages.Request;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class ControlAndStatusRequestEventArgs : EventArgs
    {
        public ControlAndStatusRequest controlAndStatusRequest { get; private set; }

        public ControlAndStatusRequestEventArgs(ControlAndStatusRequest controlAndStatusRequest)
        {
            this.controlAndStatusRequest = controlAndStatusRequest;
        }
    }
}
