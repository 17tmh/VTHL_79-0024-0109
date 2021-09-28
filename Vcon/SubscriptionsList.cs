using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vcon
{
    public class SubscriptionsList : ISubscriptionsList
    {
        UInt32 _maxId = 1024;
        Dictionary<UInt32, Subscription> _subscriptions;

        public SubscriptionsList()
        {
            _maxId = 1024;
            _subscriptions = new Dictionary<UInt32, Subscription>();
        }

        public bool TryAddSubscription(Subscription subscription)
        {
            for (UInt32 i = 1; i <= _maxId; i++)
            {
                if (_subscriptions.TryAdd(i, subscription))
                {
                    _subscriptions[i].SetId(i);
                    return true;
                }
            }

            return false;
        }

        public bool IsValidPair(string sessionId, UInt32 id)
        {
            if(_subscriptions.ContainsKey(id))
            {
                if(_subscriptions[id].SessionId == sessionId)
                {
                    return true;
                }
            }

            return false;
        }

        public bool TryRemoveSubscriptionById(UInt32 id)
        {
            if (_subscriptions.ContainsKey(id))
            {
                //_subscriptions[id].Id = 0; // Remove
                _subscriptions[id].Remove();
                _subscriptions.Remove(id);
                return true;
            }
            else
            {
                return false;
            }
        }

        public void RemoveSubscriptionsBySessionId(String sessionId)
        {
            List<UInt32> itemsToRemove = new List<UInt32>();

            // Find the items to remove.
            foreach (var subscription in _subscriptions)
            {
                if (subscription.Value.SessionId == sessionId)
                {
                    itemsToRemove.Add(subscription.Key);
                }
            }

            // Remove the items.
            foreach (var id in itemsToRemove)
            {
                TryRemoveSubscriptionById(id);
            }
        }

        public bool IsEmpty()
        {
            if (_subscriptions.Count == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Purge()
        {
            List<UInt32> itemsToRemove = this.GetSubscriptionIds();

            // Remove the items.
            foreach (var id in itemsToRemove)
            {
                _subscriptions.Remove(id);
            }
        }

        public List<UInt32> GetSubscriptionIds()
        {
            List<UInt32> subscriptionIds = new List<UInt32>();

            foreach (var subscription in _subscriptions)
            {
                subscriptionIds.Add(subscription.Key);
            }

            return subscriptionIds;
        }

        public bool SessionIdUsed(string sessionId)
        {
            foreach (var item in _subscriptions)
            {
                if(item.Value.SessionId == sessionId)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
