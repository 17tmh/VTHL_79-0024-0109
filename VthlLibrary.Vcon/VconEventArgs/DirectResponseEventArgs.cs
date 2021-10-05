using System;
using VthlLibrary.Vcon.Messages.Response;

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
