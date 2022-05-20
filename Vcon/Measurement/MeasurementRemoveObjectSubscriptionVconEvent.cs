namespace Vcon.Measurement
{
    public class MeasurementRemoveObjectSubscriptionVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public MeasurementObjectSubscription MySubscription { get; }

        public MeasurementRemoveObjectSubscriptionVconEvent(Int64 timeKey, MeasurementObjectSubscription mySubscription)
        {
            TimeKey = timeKey;
            MySubscription = mySubscription;
        }
    }
}
