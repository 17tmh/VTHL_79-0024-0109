using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class StatusEventArgs : EventArgs
    {
        public ControlAndStatusResponse Status { get; private set; }

        public StatusEventArgs(ControlAndStatusResponse status)
        {
            Status = status;
        }
    }
}
