using System;
using VthlLibrary.Vcon.Messages.Response;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class ObjectResponseEventArgs : EventArgs
    {
        public ObjectResponse ObjectResponse { get; private set; }

        public ObjectResponseEventArgs(ObjectResponse objectResponse)
        {
            ObjectResponse = objectResponse;
        }
    }
}
