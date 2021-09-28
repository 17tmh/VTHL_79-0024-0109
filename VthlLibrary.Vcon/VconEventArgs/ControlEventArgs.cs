using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class ControlEventArgs : EventArgs
    {
        public VconControl Control { get; private set; }

        public ControlEventArgs(VconControl control)
        {
            Control = control;
        }
    }
}
