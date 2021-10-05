using System;
using VthlLibrary.Vcon.Messages;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class PeriodicDataEventArgs : EventArgs
    {
        public SubscriptionDataAsync PeriodicData { get; private set; }

        public PeriodicDataEventArgs(SubscriptionDataAsync periodicData)
        {
            PeriodicData = periodicData;
        }
    }
}



