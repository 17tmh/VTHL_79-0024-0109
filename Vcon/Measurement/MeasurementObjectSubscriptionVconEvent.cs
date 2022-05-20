namespace Vcon.Measurement
{
    public class MeasurementObjectSubscriptionVconEvent : IVconEvent
    {
        public Int64 TimeKey { get; }
        public MeasurementObjectSubscription MySubscription { get; }

        public MeasurementObjectSubscriptionVconEvent(Int64 timeKey, MeasurementObjectSubscription mySubscription)
        {
            TimeKey = timeKey;
            MySubscription = mySubscription;
        }
    }
}
