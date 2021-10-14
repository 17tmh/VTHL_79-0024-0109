using System;
using VthlLibrary.Vcon.Messages.Response;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class ControlAndStatusResponseEventArgs : EventArgs
    {
        public ControlAndStatusResponse ControlAndStatusResponse { get; private set; }

        public ControlAndStatusResponseEventArgs(ControlAndStatusResponse controlAndStatusResponse)
        {
            ControlAndStatusResponse = controlAndStatusResponse;
        }
    }
}
