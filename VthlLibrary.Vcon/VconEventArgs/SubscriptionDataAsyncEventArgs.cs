using System;
using VthlLibrary.Vcon.Messages.Async;

namespace VthlLibrary.Vcon.VconEventArgs
{
    public class SubscriptionDataAsyncEventArgs : EventArgs
    {
        public SubscriptionDataAsync SubscriptionDataAsync { get; private set; }

        public SubscriptionDataAsyncEventArgs(SubscriptionDataAsync subscriptionDataAsync)
        {
            SubscriptionDataAsync = subscriptionDataAsync;
        }
    }
}



