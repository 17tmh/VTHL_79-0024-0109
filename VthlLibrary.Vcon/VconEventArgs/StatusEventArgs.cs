using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class StatusEventArgs : EventArgs
    {
        public VconStatus Status { get; private set; }

        public StatusEventArgs(VconStatus status)
        {
            Status = status;
        }
    }
}
