using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class DirectResponseEventArgs : EventArgs
    {
        public VconDirectResponse DirectResponse { get; private set; }

        public DirectResponseEventArgs(VconDirectResponse directResponse)
        {
            DirectResponse = directResponse;
        }
    }
}
