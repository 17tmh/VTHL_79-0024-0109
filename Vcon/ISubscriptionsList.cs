using System;
using System.Collections.Generic;

namespace Vcon
{
    public interface ISubscriptionsList
    {
        bool IsEmpty();
        void RemoveSubscriptionsBySessionId(string sessionId);
        bool TryAddSubscription(Subscription subscription);
        bool TryRemoveSubscriptionById(UInt32 id);
        void Purge();
        bool IsValidPair(string sessionId, UInt32 id);
        List<UInt32> GetSubscriptionIds();
        bool SessionIdUsed(string sessionId);
    }
}