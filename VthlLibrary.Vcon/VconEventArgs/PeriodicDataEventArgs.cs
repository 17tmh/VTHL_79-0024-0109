using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class PeriodicDataEventArgs : EventArgs
    {
        public VconPeriodicData PeriodicData { get; private set; }

        public PeriodicDataEventArgs(VconPeriodicData periodicData)
        {
            PeriodicData = periodicData;
        }
    }
}



