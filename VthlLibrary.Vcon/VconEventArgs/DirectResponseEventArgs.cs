using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class DirectResponseEventArgs : EventArgs
    {
        public ObjectResponse DirectResponse { get; private set; }

        public DirectResponseEventArgs(ObjectResponse directResponse)
        {
            DirectResponse = directResponse;
        }
    }
}
