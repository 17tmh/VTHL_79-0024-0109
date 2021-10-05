using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class ControlEventArgs : EventArgs
    {
        public ControlAndStatusRequest Control { get; private set; }

        public ControlEventArgs(ControlAndStatusRequest control)
        {
            Control = control;
        }
    }
}
