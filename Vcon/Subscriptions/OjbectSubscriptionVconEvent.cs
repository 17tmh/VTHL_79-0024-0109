namespace Vcon.Subscriptions
{
    public class OjbectSubscriptionVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public ObjectSubscription MySubscription { get; }

        public OjbectSubscriptionVconEvent(Int64 timeKey, ObjectSubscription mySubscription)
        {
            TimeKey = timeKey;
            MySubscription = mySubscription;
        }
    }
}
