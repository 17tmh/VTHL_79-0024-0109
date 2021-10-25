using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VthlLibrary.Vcon.Messages.Async;
using VthlLibrary.Vcon.Messages.Nested;
using VthlLibrary.Vcon.Messages.Request;

namespace Vcon.Subscriptions
{
    public class SubscriptionManager
    {
        public const UInt32 DefaultSubscriptionDataAsyncPeriod = 1000;

        public string SessionId { get; }
        public UInt32 SubscriptionDataAsyncPeriod { get; set; } // in ms
        public SendSubscriptionDataAsyncVconEvent NextSendSubscriptionDataAsyncVconEvent { get; private set; }

        public bool LastRoundSignal { get; private set; }

        private UInt64 _counter; // Should be enough to never have problems.
        private Dictionary<string, ObjectSubscription> _objectSubscriptions;
        private Dictionary<string, BitSubscription> _bitSubscriptions;

        private List<ObjectDataPlusSubscriptionId> _objectDataPlusSubscriptionIdList;
        private List<BitDataPlusSubscriptionId> _bitDataPlusSubscriptionIdList;

        public SubscriptionManager(string sessionId)
        {
            SessionId = sessionId;
            SubscriptionDataAsyncPeriod = DefaultSubscriptionDataAsyncPeriod; // 1000ms is default value
            NextSendSubscriptionDataAsyncVconEvent = new SendSubscriptionDataAsyncVconEvent(DateTime.Now.AddMilliseconds(SubscriptionDataAsyncPeriod).ToFileTime(), this);

            LastRoundSignal = false;

            _objectSubscriptions = new Dictionary<string, ObjectSubscription>();
            _bitSubscriptions = new Dictionary<string, BitSubscription>();

            _objectDataPlusSubscriptionIdList = new List<ObjectDataPlusSubscriptionId>();
            _bitDataPlusSubscriptionIdList = new List<BitDataPlusSubscriptionId>();
        }

        public ObjectSubscription AddObjectSubscription(ObjectSubscribeRequest objectSubscribeRequest)
        {
            _counter++;
            string subscriptionId = $"{SessionId}_{_counter}";
            ObjectSubscription objectSubscription = new ObjectSubscription(subscriptionId, objectSubscribeRequest.ObjectSubcribeAccess.PeriodInMs, this, objectSubscribeRequest.ObjectSubcribeAccess.ObjectAccess);
            _objectSubscriptions.Add(objectSubscription.SubscriptionId, objectSubscription);
            return objectSubscription;
        }

        public BitSubscription AddBitSubscription(BitSubscribeRequest bitSubscribeRequest)
        {
            _counter++;
            string subscriptionId = $"{SessionId}_{_counter}";
            BitSubscription bitSubscription = new BitSubscription(subscriptionId, bitSubscribeRequest.BitSubscribeAccess.PeriodInMs, this, bitSubscribeRequest.BitSubscribeAccess.BitAccess);
            _bitSubscriptions.Add(bitSubscription.SubscriptionId, bitSubscription);
            return bitSubscription;
        }

        public void RemoveObjectSubscription(string subscriptionId)
        {
            _objectSubscriptions.Remove(subscriptionId);
        }

        public void RemoveBitSubscription(string subscriptionId)
        {
            _bitSubscriptions.Remove(subscriptionId);
        }

        public bool TryGetObjectSubscription(string subscriptionId, out ObjectSubscription objectSubscription)
        {
            return _objectSubscriptions.TryGetValue(subscriptionId, out objectSubscription);
        }

        public bool TryGetBitSubscription(string subscriptionId, out BitSubscription bitSubscription)
        {
            return _bitSubscriptions.TryGetValue(subscriptionId, out bitSubscription);
        }

        public bool NothingToManageAnyMore()
        {
            return (_objectSubscriptions.Count == 0) && (_bitSubscriptions.Count == 0);
        }

        public void UpdateNextSendSubscriptionDataAsyncVconEvent()
        {
            NextSendSubscriptionDataAsyncVconEvent = new SendSubscriptionDataAsyncVconEvent(DateTime.FromFileTime(NextSendSubscriptionDataAsyncVconEvent.TimeKey).AddMilliseconds(SubscriptionDataAsyncPeriod).ToFileTime(), this);
        }

        public void AddObjectDataPlusSubscriptionId(ObjectDataPlusSubscriptionId objectDataPlusSubscriptionId)
        {
            _objectDataPlusSubscriptionIdList.Add(objectDataPlusSubscriptionId);
        }

        public void AddBitDataPlusSubscriptionId(BitDataPlusSubscriptionId bitDataPlusSubscriptionId)
        {
            _bitDataPlusSubscriptionIdList.Add(bitDataPlusSubscriptionId);
        }

        public void ClearSubscriptionDataLists()
        {
            _objectDataPlusSubscriptionIdList.Clear();
            _bitDataPlusSubscriptionIdList.Clear();
        }

        public SubscriptionDataAsync GetSubscriptionDataAsyncMessage()
        {
            return new SubscriptionDataAsync(SessionId, _objectDataPlusSubscriptionIdList, _bitDataPlusSubscriptionIdList);
        }

        public void SetLastRoundSignal()
        {
            LastRoundSignal = true;
        }

        public List<string> GetAllSubscriptionsIds()
        {
            List<string> result = new List<string>();

            foreach (var item in _objectSubscriptions)
            {
                result.Add(item.Key);
            }
            foreach (var item in _bitSubscriptions)
            {
                result.Add(item.Key);
            }

            return result;
        }
    }
}
