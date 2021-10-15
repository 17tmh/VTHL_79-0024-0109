using System;

namespace VthlLibrary.Vcon
{
    public class VconMessageEventArgs : EventArgs
    {
        public IVconMessage VconMessage { get; private set; }

        public VconMessageEventArgs(IVconMessage vconMessage)
        {
            VconMessage = vconMessage;
        }
    }
}
